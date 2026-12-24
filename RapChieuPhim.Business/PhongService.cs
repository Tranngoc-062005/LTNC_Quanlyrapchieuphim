using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService
{
    public async Task<List<Phong>> LayPhongAsync(string tuKhoa = "")
    {
        using var dal = moDal();
        return await dal.LayPhongAsync(tuKhoa.Trim());
    }

    public async Task<List<Ghe>> LayGheAsync(int phongId)
    {
        using var dal = moDal();
        return await dal.LayGheAsync(phongId);
    }

    public async Task TaoPhongAsync(string ten, int soHang, int soGheMoiHang)
    {
        var phong = new Phong { TenPhong = ten.Trim(), SoHang = soHang, SoGheMoiHang = soGheMoiHang };
        KiemTraDuLieu.BaoDamHopLe(phong);

        var kyHieuGhe = new List<string>();
        for (int hang = 0; hang < soHang; hang++)
        {
            char tenHang = (char)('A' + hang);
            for (int cot = 1; cot <= soGheMoiHang; cot++)
                kyHieuGhe.Add($"{tenHang}{cot}");
        }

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

    // Chỉ đổi tên. Số hàng và số ghế gắn với danh sách ghế đã tạo nên giữ nguyên.
    public async Task DoiTenPhongAsync(int phongId, string tenMoi)
    {
        using var dal = moDal();
        var phong = await dal.TimPhongAsync(phongId)
            ?? throw new InvalidOperationException("Phòng không còn trong danh sách.");
        phong.TenPhong = tenMoi.Trim();
        KiemTraDuLieu.BaoDamHopLe(phong);
        try
        {
            await dal.SuaPhongAsync(phong);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new InvalidOperationException("Tên phòng đã tồn tại. Hãy chọn tên khác.");
        }
    }

    // Nghiệp vụ trên hai bảng Ghe và Phong: lỗi ở bước nào thì cả hai bảng giữ nguyên.
    public async Task XoaPhongAsync(int phongId)
    {
        using var dal = moDal();
        await using var transaction = await dal.MoGiaoDichAsync();
        var phong = await dal.TimPhongAsync(phongId)
            ?? throw new InvalidOperationException("Phòng không còn trong danh sách.");
        if (await dal.PhongCoSuatAsync(phongId))
            throw new InvalidOperationException("Phòng đã có suất chiếu nên không thể xóa.");
        await dal.XoaPhongAsync(phong);
        await transaction.CommitAsync();
    }
}
