using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    // Ghế này có đúng là của phòng đang chiếu không?
    public Task<bool> GheThuocPhongAsync(int gheId, int phongId) =>
        db.Ghe.AnyAsync(g => g.Id == gheId && g.PhongId == phongId);

    // Tìm vé của một ghế trong một suất. Trả về null nếu ghế còn trống.
    public Task<Ve?> TimVeAsync(int suatId, int gheId) =>
        db.Ve.SingleOrDefaultAsync(v => v.SuatChieuId == suatId && v.GheId == gheId);

    // Vé đã thu tiền chưa? (có dòng trong bảng ThanhToan hay không)
    public Task<bool> DaThuTienAsync(int veId) => db.ThanhToan.AnyAsync(t => t.VeId == veId);

    // Lấy mọi ghế của suất kèm trạng thái. DefaultIfEmpty giữ lại cả ghế chưa có vé (left join).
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

    // Thêm vé. Sau SaveChangesAsync, ve.Id có giá trị do CSDL cấp.
    public async Task ThemVeAsync(Ve ve)
    {
        db.Ve.Add(ve);
        await db.SaveChangesAsync();
    }

    // Ghi nhận đã thu tiền cho một vé.
    public async Task ThuTienAsync(int veId, DateTime lucThu)
    {
        db.ThanhToan.Add(new ThanhToan { VeId = veId, LucThu = lucThu });
        await db.SaveChangesAsync();
    }

    // Hủy đặt: xóa vé, ghế trở lại trống.
    public async Task XoaDatAsync(Ve ve)
    {
        db.Ve.Remove(ve);
        await db.SaveChangesAsync();
    }
}
