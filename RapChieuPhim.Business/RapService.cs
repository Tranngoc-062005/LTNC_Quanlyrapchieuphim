using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RapChieuPhim.DAL;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService : IRapService
{
    private readonly Func<IRapDal> moDal;

    public RapService(Func<IRapDal> moDal) => this.moDal = moDal;

    public async Task KhoiTaoAsync()
    {
        using var dal = moDal();
        await dal.KhoiTaoAsync();
    }

    public async Task<List<Phim>> LayPhimAsync()
    {
        using var dal = moDal();
        return await dal.LayPhimAsync();
    }

    public async Task<List<Phong>> LayPhongAsync()
    {
        using var dal = moDal();
        return await dal.LayPhongAsync();
    }

    public async Task<List<Ghe>> LayGheAsync(int phongId)
    {
        using var dal = moDal();
        return await dal.LayGheAsync(phongId);
    }

    public async Task<List<DongLichChieu>> LayLichAsync()
    {
        using var dal = moDal();
        return await dal.LayLichAsync();
    }

    public async Task LuuPhimAsync(Phim? banGoc, string ten, int soPhut)
    {
        ten = ten.Trim();
        if (ten.Length < 1 || ten.Length > 150)
            throw new ArgumentException("Tên phim cần có từ 1 đến 150 ký tự.");
        if (soPhut < 1 || soPhut > 1440)
            throw new ArgumentException("Thời lượng phải nằm trong khoảng 1–1440 phút.");

        var phim = new Phim
        {
            Id = banGoc?.Id ?? 0,
            PhienBan = banGoc?.PhienBan ?? Array.Empty<byte>(),
            TenPhim = ten,
            ThoiLuongPhut = soPhut
        };
        using var dal = moDal();
        try
        {
            await dal.LuuPhimAsync(phim);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Phim đã được sửa hoặc xóa ở cửa sổ khác. Hãy tải lại danh sách.");
        }
    }

    public async Task XoaPhimAsync(Phim phim)
    {
        using var dal = moDal();
        if (await dal.DaXepLichAsync(phim.Id))
            throw new InvalidOperationException("Phim đã có suất chiếu nên không thể xóa.");
        try
        {
            await dal.XoaPhimAsync(phim);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Dữ liệu phim đã thay đổi. Hãy tải lại danh sách.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            throw new InvalidOperationException("Phim đang được dùng trong lịch chiếu.");
        }
    }

    public async Task TaoPhongAsync(string ten, int soHang, int soGheMoiHang)
    {
        ten = ten.Trim();
        if (ten.Length < 1 || ten.Length > 60)
            throw new ArgumentException("Tên phòng cần có từ 1 đến 60 ký tự.");
        if (soHang < 1 || soHang > 26 || soGheMoiHang < 1 || soGheMoiHang > 50)
            throw new ArgumentException("Mỗi phòng có 1–26 hàng và 1–50 ghế mỗi hàng.");

        var kyHieuGhe = new List<string>();
        for (int hang = 0; hang < soHang; hang++)
        {
            char tenHang = (char)('A' + hang);
            for (int cot = 1; cot <= soGheMoiHang; cot++)
                kyHieuGhe.Add($"{tenHang}{cot}");
        }

        var phong = new Phong { TenPhong = ten, SoHang = soHang, SoGheMoiHang = soGheMoiHang };
        using var dal = moDal();
        try
        {
            await dal.ThemPhongAsync(phong, kyHieuGhe);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new InvalidOperationException("Tên phòng đã tồn tại. Hãy chọn tên khác.");
        }
    }

    public async Task XepSuatAsync(int phimId, int phongId, DateTime batDau)
    {
        using var dal = moDal();
        await using var transaction = await dal.MoGiaoDichAsync();
        var phim = await dal.TimPhimAsync(phimId)
            ?? throw new InvalidOperationException("Phim không còn trong danh sách.");
        if (!await dal.CoPhongAsync(phongId))
            throw new InvalidOperationException("Phòng không còn trong danh sách.");

        batDau = new DateTime(batDau.Year, batDau.Month, batDau.Day, batDau.Hour, batDau.Minute, 0);
        DateTime ketThuc = batDau.AddMinutes(phim.ThoiLuongPhut);
        if (await dal.TrungLichAsync(phongId, batDau, ketThuc))
            throw new InvalidOperationException("Phòng đã có suất chiếu trong khoảng giờ này.");

        var suat = new SuatChieu { PhimId = phimId, PhongId = phongId, BatDau = batDau, KetThuc = ketThuc };
        await dal.ThemSuatAsync(suat);
        await transaction.CommitAsync();
    }
}
