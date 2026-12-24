using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    public Task<List<Phong>> LayPhongAsync(string tuKhoa = "")
    {
        var truyVan = db.Phong.AsNoTracking();
        if (tuKhoa.Length > 0)
            truyVan = truyVan.Where(p => p.TenPhong.Contains(tuKhoa));
        return truyVan.OrderBy(p => p.TenPhong).ToListAsync();
    }

    public Task<List<Ghe>> LayGheAsync(int phongId) =>
        db.Ghe.AsNoTracking().Where(g => g.PhongId == phongId)
            .OrderBy(g => g.KyHieu.Substring(0, 1)).ThenBy(g => g.KyHieu.Length)
            .ThenBy(g => g.KyHieu).ToListAsync();

    public Task<Phong?> TimPhongAsync(int id) => db.Phong.SingleOrDefaultAsync(p => p.Id == id);

    public Task<bool> PhongCoSuatAsync(int phongId) => db.SuatChieu.AnyAsync(s => s.PhongId == phongId);

    public async Task ThemPhongAsync(Phong phong, List<string> kyHieuGhe)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        db.Phong.Add(phong);
        await db.SaveChangesAsync();
        foreach (string kyHieu in kyHieuGhe)
            db.Ghe.Add(new Ghe { PhongId = phong.Id, KyHieu = kyHieu });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task SuaPhongAsync(Phong phong)
    {
        db.Phong.Update(phong);
        await db.SaveChangesAsync();
    }

    // Xóa bảng con Ghe trước, bảng cha Phong sau. Business mở giao dịch bao cả hai bước.
    public async Task XoaPhongAsync(Phong phong)
    {
        db.Ghe.RemoveRange(await db.Ghe.Where(g => g.PhongId == phong.Id).ToListAsync());
        await db.SaveChangesAsync();
        db.Phong.Remove(phong);
        await db.SaveChangesAsync();
    }
}
