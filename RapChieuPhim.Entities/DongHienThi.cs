namespace RapChieuPhim.Entities;

// Các dòng dữ liệu ghép từ nhiều bảng, dùng để hiển thị trên DataGridView.
public sealed record DongLichChieu(int Id, int PhimId, int PhongId, string TenPhim, string TenPhong,
    DateTime BatDau, DateTime KetThuc);

public sealed record DongGhe(int GheId, string KyHieu, int? VeId, string TenKhach, int? GiaVe, bool DaBan)
{
    public string TrangThai => DaBan ? "Đã bán" : VeId.HasValue ? "Đã đặt" : "Trống";
}

public sealed record DongDoanhThu(int PhimId, string TenPhim, int SoVe, long DoanhThu);
