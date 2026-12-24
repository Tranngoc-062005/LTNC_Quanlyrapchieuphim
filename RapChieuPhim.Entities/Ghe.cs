namespace RapChieuPhim.Entities;

// Lớp thực thể Ghe: một ghế cố định trong phòng, được tạo cùng lúc với phòng.
public class Ghe
{
    public int Id { get; set; }
    // Khóa ngoại: ghế thuộc phòng nào.
    public int PhongId { get; set; }
    // Chữ là hàng, số là vị trí trong hàng. Ví dụ B5 là hàng B, ghế thứ 5.
    public string KyHieu { get; set; } = string.Empty;
}
