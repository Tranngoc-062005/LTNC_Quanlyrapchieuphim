using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    public Task<List<Phim>> LayPhimAsync(string tuKhoa = "")
    {
        var truyVan = db.Phim.AsNoTracking();
        if (tuKhoa.Length > 0)
            truyVan = truyVan.Where(p => p.TenPhim.Contains(tuKhoa));
        return truyVan.OrderBy(p => p.TenPhim).ThenBy(p => p.Id).ToListAsync();
    }

    public Task<Phim?> TimPhimAsync(int id) =>
        db.Phim.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);

    public Task<bool> DaXepLichAsync(int phimId) => db.SuatChieu.AnyAsync(s => s.PhimId == phimId);

    public async Task LuuPhimAsync(Phim phim)
    {
        if (phim.Id == 0)
            db.Phim.Add(phim);
        else
            db.Phim.Update(phim);
        await db.SaveChangesAsync();
    }

    public async Task XoaPhimAsync(Phim phim)
    {
        db.Phim.Remove(phim);
        await db.SaveChangesAsync();
    }
}
