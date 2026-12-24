using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    public Task<bool> GheThuocPhongAsync(int gheId, int phongId) =>
        db.Ghe.AnyAsync(g => g.Id == gheId && g.PhongId == phongId);

    public Task<Ve?> TimVeAsync(int suatId, int gheId) =>
        db.Ve.SingleOrDefaultAsync(v => v.SuatChieuId == suatId && v.GheId == gheId);

    public Task<bool> DaThuTienAsync(int veId) => db.ThanhToan.AnyAsync(t => t.VeId == veId);

    public Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId) =>
        (from s in db.SuatChieu
         join g in db.Ghe on s.PhongId equals g.PhongId
         join v in db.Ve on new { SuatChieuId = s.Id, GheId = g.Id }
             equals new { v.SuatChieuId, v.GheId } into dsVe
         from v in dsVe.DefaultIfEmpty()
         where s.Id == suatId
         orderby g.KyHieu.Substring(0, 1), g.KyHieu.Length, g.KyHieu
         select new DongGhe(g.Id, g.KyHieu, v == null ? (int?)null : v.Id,
             v == null ? "" : v.TenKhach, v == null ? (int?)null : v.GiaVe,
             v != null && db.ThanhToan.Any(t => t.VeId == v.Id))).ToListAsync();

    public async Task ThemVeAsync(Ve ve)
    {
        db.Ve.Add(ve);
        await db.SaveChangesAsync();
    }

    public async Task ThuTienAsync(int veId, DateTime lucThu)
    {
        db.ThanhToan.Add(new ThanhToan { VeId = veId, LucThu = lucThu });
        await db.SaveChangesAsync();
    }

    public async Task XoaDatAsync(Ve ve)
    {
        db.Ve.Remove(ve);
        await db.SaveChangesAsync();
    }
}
