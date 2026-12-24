using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService
{
    public async Task<List<Phim>> LayPhimAsync(string tuKhoa = "")
    {
        using var dal = moDal();
        return await dal.LayPhimAsync(tuKhoa.Trim());
    }

    public async Task LuuPhimAsync(Phim? banGoc, string ten, int soPhut)
    {
        var phim = new Phim
        {
            Id = banGoc?.Id ?? 0,
            PhienBan = banGoc?.PhienBan ?? Array.Empty<byte>(),
            TenPhim = ten.Trim(),
            ThoiLuongPhut = soPhut
        };
        KiemTraDuLieu.BaoDamHopLe(phim);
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
}
