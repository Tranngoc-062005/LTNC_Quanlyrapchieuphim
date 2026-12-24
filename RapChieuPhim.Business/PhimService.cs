using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService
{
    // Lấy danh sách phim, có thể tìm theo tên.
    public async Task<List<Phim>> LayPhimAsync(string tuKhoa = "")
    {
        using var dal = moDal();
        return await dal.LayPhimAsync(XuLyChuoi.CatKhoangTrang(tuKhoa));
    }

    // Thêm phim mới (banGoc = null) hoặc sửa phim đã có.
    public async Task LuuPhimAsync(Phim? banGoc, string ten, int soPhut)
    {
        // Khi sửa, giữ Id và PhienBan của bản gốc để EF biết sửa dòng nào và có ai sửa trước không.
        var phim = new Phim
        {
            Id = banGoc?.Id ?? 0,
            PhienBan = banGoc?.PhienBan ?? Array.Empty<byte>(),
            TenPhim = XuLyChuoi.CatKhoangTrang(ten),
            ThoiLuongPhut = soPhut
        };
        KiemTraDuLieu.KiemTraPhim(phim);
        using var dal = moDal();
        try
        {
            await dal.LuuPhimAsync(phim);
        }
        catch (DbUpdateConcurrencyException)
        {
            // PhienBan không còn khớp: người khác đã sửa hoặc xóa phim này.
            throw new InvalidOperationException("Phim đã được sửa hoặc xóa ở cửa sổ khác. Hãy tải lại danh sách.");
        }
    }

    // Xóa phim. Phim đã có suất chiếu thì không cho xóa.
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
            // 547 là lỗi khóa ngoại: suất chiếu vừa được thêm ngay sau bước kiểm tra ở trên.
            throw new InvalidOperationException("Phim đang được dùng trong lịch chiếu.");
        }
    }
}
