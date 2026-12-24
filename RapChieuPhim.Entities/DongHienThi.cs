namespace RapChieuPhim.Entities;

// Các dòng dữ liệu ghép từ nhiều bảng, dùng để hiển thị trên DataGridView.

// Một dòng trong bảng lịch chiếu: ghép SuatChieu với tên phim và tên phòng.
public sealed record DongLichChieu(int Id, int PhimId, int PhongId, string TenPhim, string TenPhong,
    DateTime BatDau, DateTime KetThuc);

// Một dòng trong bảng ghế của quầy vé. VeId = null nghĩa là ghế chưa có vé.
public sealed record DongGhe(int GheId, string KyHieu, int? VeId, string TenKhach, int? GiaVe, bool DaBan)
{
    // Suy ra trạng thái từ dữ liệu, không lưu riêng trong CSDL.
    public string TrangThai => DaBan ? "Đã bán" : VeId.HasValue ? "Đã đặt" : "Trống";
}

// Một dòng trong bảng doanh thu.
public sealed record DongDoanhThu(int PhimId, string TenPhim, int SoVe, long DoanhThu);

// Một vé đã thu tiền: thuộc phim nào, giá bao nhiêu. Business cộng các dòng này thành doanh thu.
public sealed record VeDaThu(int PhimId, int GiaVe);
