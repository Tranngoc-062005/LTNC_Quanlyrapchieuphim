using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.DAL;

public sealed record DongLichChieu(int Id, string TenPhim, string TenPhong, DateTime BatDau, DateTime KetThuc);

public sealed partial class RapDal : IRapDal
{
    private readonly RapDbContext db;

    public RapDal(RapDbContext db) => this.db = db;

    public Task KhoiTaoAsync() => db.Database.MigrateAsync();
    public Task<IDbContextTransaction> MoGiaoDichAsync() =>
        db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

    public Task<List<Phim>> LayPhimAsync() =>
        db.Phim.AsNoTracking().OrderBy(p => p.TenPhim).ThenBy(p => p.Id).ToListAsync();

    public Task<List<Phong>> LayPhongAsync() =>
        db.Phong.AsNoTracking().OrderBy(p => p.TenPhong).ToListAsync();

    public Task<List<Ghe>> LayGheAsync(int phongId) =>
        db.Ghe.AsNoTracking().Where(g => g.PhongId == phongId)
            .OrderBy(g => g.KyHieu.Substring(0, 1)).ThenBy(g => g.KyHieu.Length)
            .ThenBy(g => g.KyHieu).ToListAsync();

    public Task<List<DongLichChieu>> LayLichAsync() =>
        (from s in db.SuatChieu
         join p in db.Phim on s.PhimId equals p.Id
         join r in db.Phong on s.PhongId equals r.Id
         orderby s.BatDau, r.TenPhong, s.Id
         select new DongLichChieu(s.Id, p.TenPhim, r.TenPhong, s.BatDau, s.KetThuc)).ToListAsync();

    public Task<Phim?> TimPhimAsync(int id) =>
        db.Phim.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);

    public Task<bool> CoPhongAsync(int phongId) => db.Phong.AnyAsync(p => p.Id == phongId);

    public Task<bool> DaXepLichAsync(int phimId) => db.SuatChieu.AnyAsync(s => s.PhimId == phimId);

    public Task<bool> TrungLichAsync(int phongId, DateTime batDau, DateTime ketThuc) =>
        db.SuatChieu.AnyAsync(s => s.PhongId == phongId && s.BatDau < ketThuc && batDau < s.KetThuc);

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

    public async Task ThemSuatAsync(SuatChieu suat)
    {
        db.SuatChieu.Add(suat);
        await db.SaveChangesAsync();
    }

    public void Dispose() => db.Dispose();
}
