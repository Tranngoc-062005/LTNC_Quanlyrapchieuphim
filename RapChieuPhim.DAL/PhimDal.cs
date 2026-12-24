using Microsoft.EntityFrameworkCore;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

public sealed partial class RapDal
{
    // Lấy danh sách phim. Có từ khóa thì chỉ lấy phim có tên chứa từ khóa đó.
    public Task<List<Phim>> LayPhimAsync(string tuKhoa = "")
    {
        // AsNoTracking: chỉ đọc để hiển thị nên EF không cần theo dõi thay đổi.
        var truyVan = db.Phim.AsNoTracking();
        if (tuKhoa.Length > 0)
            truyVan = truyVan.Where(p => p.TenPhim.Contains(tuKhoa));
        return truyVan.OrderBy(p => p.TenPhim).ThenBy(p => p.Id).ToListAsync();
    }

    // Tìm một phim theo mã. Trả về null nếu không có.
    public Task<Phim?> TimPhimAsync(int id) =>
        db.Phim.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id);

    // Phim đã được xếp suất chiếu nào chưa?
    public Task<bool> DaXepLichAsync(int phimId) => db.SuatChieu.AnyAsync(s => s.PhimId == phimId);

    // Id = 0 là phim mới thì thêm, ngược lại thì sửa.
    public async Task LuuPhimAsync(Phim phim)
    {
        if (phim.Id == 0)
            db.Phim.Add(phim);
        else
            db.Phim.Update(phim);
        await db.SaveChangesAsync();
    }

    // Xóa một phim khỏi bảng Phim.
    public async Task XoaPhimAsync(Phim phim)
    {
        db.Phim.Remove(phim);
        await db.SaveChangesAsync();
    }
}
