using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    // Lấy các vé đã thu tiền trong khoảng ngày. Vé đang đặt không có ThanhToan nên không xuất hiện.
    // DAL chỉ lấy dữ liệu, việc đếm vé và cộng tiền do Business tự làm.
    public Task<List<VeDaThu>> LayVeDaThuAsync(DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        IQueryable<ThanhToan> thanhToan = db.ThanhToan;
        if (tuNgay.HasValue)
        {
            DateTime tu = tuNgay.Value.Date;
            thanhToan = thanhToan.Where(t => t.LucThu >= tu);
        }
        if (denNgay.HasValue)
        {
            // Lấy trọn ngày cuối: thu trước 0 giờ của ngày hôm sau.
            DateTime truoc = denNgay.Value.Date.AddDays(1);
            thanhToan = thanhToan.Where(t => t.LucThu < truoc);
        }

        // Đi từ khoản thu sang vé để biết giá, sang suất chiếu để biết phim.
        return (from t in thanhToan
                join v in db.Ve on t.VeId equals v.Id
                join s in db.SuatChieu on v.SuatChieuId equals s.Id
                select new VeDaThu(s.PhimId, v.GiaVe)).ToListAsync();
    }
}
