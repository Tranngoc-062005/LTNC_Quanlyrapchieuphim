using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    // Lấy danh sách phòng. Có từ khóa thì lọc theo tên.
    public Task<List<Phong>> LayPhongAsync(string tuKhoa = "")
    {
        var truyVan = db.Phong.AsNoTracking();
        if (tuKhoa.Length > 0)
            truyVan = truyVan.Where(p => p.TenPhong.Contains(tuKhoa));
        return truyVan.OrderBy(p => p.TenPhong).ToListAsync();
    }

    // Lấy ghế của một phòng. Xếp theo chữ hàng, rồi độ dài ký hiệu, để A10 đứng sau A9.
    public Task<List<Ghe>> LayGheAsync(int phongId) =>
        db.Ghe.AsNoTracking().Where(g => g.PhongId == phongId)
            .OrderBy(g => g.KyHieu.Substring(0, 1)).ThenBy(g => g.KyHieu.Length)
            .ThenBy(g => g.KyHieu).ToListAsync();

    // Tìm một phòng theo mã. Trả về null nếu không có.
    public Task<Phong?> TimPhongAsync(int id) => db.Phong.SingleOrDefaultAsync(p => p.Id == id);

    // Phòng đã có suất chiếu nào chưa?
    public Task<bool> PhongCoSuatAsync(int phongId) => db.SuatChieu.AnyAsync(s => s.PhongId == phongId);

    // Thêm phòng và toàn bộ ghế trong một giao dịch: hoặc có đủ cả hai, hoặc không có gì.
    public async Task ThemPhongAsync(Phong phong, List<string> kyHieuGhe)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        // Lưu phòng trước để CSDL cấp Id, vì mỗi ghế cần PhongId.
        db.Phong.Add(phong);
        await db.SaveChangesAsync();
        foreach (string kyHieu in kyHieuGhe)
            db.Ghe.Add(new Ghe { PhongId = phong.Id, KyHieu = kyHieu });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    // Lưu thông tin phòng đã sửa.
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
