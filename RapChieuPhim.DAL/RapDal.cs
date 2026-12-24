using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace RapChieuPhim.DAL;

// Lớp truy cập dữ liệu, chỉ đọc và ghi, không quyết định nghiệp vụ.
// Lớp được chia thành nhiều tệp bằng từ khóa partial, đây là phần dùng chung. Truy vấn của từng chức năng nằm ở PhimDal, PhongDal, LichChieuDal, QuayVeDal, DoanhThuDal.
public sealed partial class RapDal : IRapDal
{
    private readonly RapDbContext db;

    // Nhận DbContext từ bên ngoài qua constructor.
    public RapDal(RapDbContext db) => this.db = db;

    // Tạo CSDL nếu chưa có và áp dụng các migration còn thiếu.
    public Task KhoiTaoAsync() => db.Database.MigrateAsync();

    // Mở giao dịch mức Serializable: dữ liệu đã đọc trong giao dịch không bị nơi khác sửa xen vào.
    public Task<IDbContextTransaction> MoGiaoDichAsync() =>
        db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

    // Đóng kết nối khi dùng xong (được gọi tự động nhờ từ khóa using).
    public void Dispose() => db.Dispose();
}
