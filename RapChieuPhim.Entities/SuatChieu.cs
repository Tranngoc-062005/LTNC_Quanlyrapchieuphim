namespace RapChieuPhim.Entities;

// Lớp thực thể SuatChieu: một lần chiếu một phim ở một phòng, trong một khoảng giờ.
public class SuatChieu
{
    public int Id { get; set; }
    // Khóa ngoại đến Phim và Phong.
    public int PhimId { get; set; }
    public int PhongId { get; set; }
    public DateTime BatDau { get; set; }
    // Business tự tính: giờ bắt đầu + thời lượng phim.
    public DateTime KetThuc { get; set; }
}
