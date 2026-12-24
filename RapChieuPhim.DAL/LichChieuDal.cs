using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    // Lấy lịch chiếu kèm tên phim, tên phòng. Hai điều kiện lọc đều không bắt buộc.
    public Task<List<DongLichChieu>> LayLichAsync(DateTime? ngay = null, string tenPhim = "")
    {
        // Lọc theo ngày: từ 0 giờ ngày đó đến trước 0 giờ ngày hôm sau.
        IQueryable<SuatChieu> suat = db.SuatChieu;
        if (ngay.HasValue)
        {
            DateTime dauNgay = ngay.Value.Date, cuoiNgay = dauNgay.AddDays(1);
            suat = suat.Where(s => s.BatDau >= dauNgay && s.BatDau < cuoiNgay);
        }
        // Lọc theo tên phim.
        IQueryable<Phim> phim = db.Phim;
        if (tenPhim.Length > 0)
            phim = phim.Where(p => p.TenPhim.Contains(tenPhim));

        // Ghép ba bảng SuatChieu, Phim, Phong.
        return (from s in suat
                join p in phim on s.PhimId equals p.Id
                join r in db.Phong on s.PhongId equals r.Id
                orderby s.BatDau, r.TenPhong, s.Id
                select new DongLichChieu(s.Id, p.Id, r.Id, p.TenPhim, r.TenPhong, s.BatDau, s.KetThuc))
            .ToListAsync();
    }

    // Tìm một suất theo mã. Trả về null nếu không có.
    public Task<SuatChieu?> TimSuatAsync(int id) =>
        db.SuatChieu.AsNoTracking().SingleOrDefaultAsync(s => s.Id == id);

    // Kiểm tra trùng giờ trong cùng phòng. Hai khoảng giờ giao nhau khi:
    // suất cũ bắt đầu trước lúc suất mới kết thúc VÀ suất mới bắt đầu trước lúc suất cũ kết thúc.
    // boQuaSuatId: khi sửa một suất, không so suất đó với chính nó.
    public Task<bool> TrungLichAsync(int phongId, DateTime batDau, DateTime ketThuc, int boQuaSuatId = 0) =>
        db.SuatChieu.AnyAsync(s => s.PhongId == phongId && s.Id != boQuaSuatId
            && s.BatDau < ketThuc && batDau < s.KetThuc);

    // Suất đã có vé đặt hoặc bán chưa?
    public Task<bool> SuatCoVeAsync(int suatId) => db.Ve.AnyAsync(v => v.SuatChieuId == suatId);

    // Id = 0 là suất mới thì thêm, ngược lại thì sửa.
    public async Task LuuSuatAsync(SuatChieu suat)
    {
        if (suat.Id == 0)
            db.SuatChieu.Add(suat);
        else
            db.SuatChieu.Update(suat);
        await db.SaveChangesAsync();
    }

    // Xóa một suất khỏi bảng SuatChieu.
    public async Task XoaSuatAsync(SuatChieu suat)
    {
        db.SuatChieu.Remove(suat);
        await db.SaveChangesAsync();
    }
}
