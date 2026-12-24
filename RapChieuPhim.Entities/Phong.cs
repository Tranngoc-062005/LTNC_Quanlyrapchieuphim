using System.ComponentModel.DataAnnotations;

namespace RapChieuPhim.Entities;

// Lớp thực thể Phong: một phòng chiếu. Số ghế của phòng = SoHang x SoGheMoiHang.
public class Phong
{
    // Khóa chính, CSDL tự tăng.
    public int Id { get; set; }

    [Required(ErrorMessage = "Phải nhập tên phòng.")]
    [StringLength(60, ErrorMessage = "Tên phòng tối đa 60 ký tự.")]
    public string TenPhong { get; set; } = string.Empty;

    [Range(1, 26, ErrorMessage = "Mỗi phòng có 1–26 hàng ghế.")]
    public int SoHang { get; set; }

    [Range(1, 50, ErrorMessage = "Mỗi hàng có 1–50 ghế.")]
    public int SoGheMoiHang { get; set; }
}
