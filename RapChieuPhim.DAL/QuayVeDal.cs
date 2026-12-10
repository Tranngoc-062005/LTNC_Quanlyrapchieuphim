using Microsoft.EntityFrameworkCore;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.DAL;

public sealed record DongGhe(int GheId, string KyHieu, int? VeId, string TenKhach, int? GiaVe, bool DaBan)
{
    public string TrangThai => DaBan ? "Đã bán" : VeId.HasValue ? "Đã đặt" : "Trống";
}

public sealed record DongDoanhThu(int PhimId, string TenPhim, int SoVe, long DoanhThu);

public sealed partial class RapDal
{
    public Task<SuatChieu?> TimSuatAsync(int id) =>
        db.SuatChieu.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id);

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

    public Task<List<DongDoanhThu>> LayDoanhThuAsync()
    {
        var daThu = from t in db.ThanhToan
                    join v in db.Ve on t.VeId equals v.Id
                    join s in db.SuatChieu on v.SuatChieuId equals s.Id
                    select new { s.PhimId, v.GiaVe };

        return (from p in db.Phim
                orderby p.TenPhim, p.Id
                select new DongDoanhThu(p.Id, p.TenPhim,
                    daThu.Count(v => v.PhimId == p.Id),
                    daThu.Where(v => v.PhimId == p.Id).Sum(v => (long?)v.GiaVe) ?? 0L))
                .ToListAsync();
    }
}
