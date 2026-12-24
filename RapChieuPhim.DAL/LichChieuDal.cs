using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    public Task<List<DongLichChieu>> LayLichAsync(DateTime? ngay = null, string tenPhim = "")
    {
        IQueryable<SuatChieu> suat = db.SuatChieu;
        if (ngay.HasValue)
        {
            DateTime dauNgay = ngay.Value.Date, cuoiNgay = dauNgay.AddDays(1);
            suat = suat.Where(s => s.BatDau >= dauNgay && s.BatDau < cuoiNgay);
        }
        IQueryable<Phim> phim = db.Phim;
        if (tenPhim.Length > 0)
            phim = phim.Where(p => p.TenPhim.Contains(tenPhim));

        return (from s in suat
                join p in phim on s.PhimId equals p.Id
                join r in db.Phong on s.PhongId equals r.Id
                orderby s.BatDau, r.TenPhong, s.Id
                select new DongLichChieu(s.Id, p.Id, r.Id, p.TenPhim, r.TenPhong, s.BatDau, s.KetThuc))
            .ToListAsync();
    }

    public Task<SuatChieu?> TimSuatAsync(int id) =>
        db.SuatChieu.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id);

    // boQuaSuatId: khi sửa một suất, không so suất đó với chính nó.
    public Task<bool> TrungLichAsync(int phongId, DateTime batDau, DateTime ketThuc, int boQuaSuatId = 0) =>
        db.SuatChieu.AnyAsync(s => s.PhongId == phongId && s.Id != boQuaSuatId
            && s.BatDau < ketThuc && batDau < s.KetThuc);

    public Task<bool> SuatCoVeAsync(int suatId) => db.Ve.AnyAsync(v => v.SuatChieuId == suatId);

    public async Task LuuSuatAsync(SuatChieu suat)
    {
        if (suat.Id == 0)
            db.SuatChieu.Add(suat);
        else
            db.SuatChieu.Update(suat);
        await db.SaveChangesAsync();
    }

    public async Task XoaSuatAsync(SuatChieu suat)
    {
        db.SuatChieu.Remove(suat);
        await db.SaveChangesAsync();
    }
}
