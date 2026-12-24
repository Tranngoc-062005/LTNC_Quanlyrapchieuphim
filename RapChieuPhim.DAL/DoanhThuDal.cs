using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    // Tính theo ngày thu tiền. denNgay được tính trọn ngày.
    public Task<List<DongDoanhThu>> LayDoanhThuAsync(DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        IQueryable<ThanhToan> thanhToan = db.ThanhToan;
        if (tuNgay.HasValue)
        {
            DateTime tu = tuNgay.Value.Date;
            thanhToan = thanhToan.Where(t => t.LucThu >= tu);
        }
        if (denNgay.HasValue)
        {
            DateTime truoc = denNgay.Value.Date.AddDays(1);
            thanhToan = thanhToan.Where(t => t.LucThu < truoc);
        }
        var daThu = from t in thanhToan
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
