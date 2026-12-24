using System.ComponentModel.DataAnnotations;

namespace RapChieuPhim.Entities;

// Lớp thực thể Phim, tương ứng bảng Phim trong CSDL.
// [Required], [StringLength] cho EF Core biết cột bắt buộc nhập và độ dài tối đa.
public class Phim
{
    // Khóa chính, CSDL tự tăng.
    public int Id { get; set; }

    [Required(ErrorMessage = "Phải nhập tên phim.")]
    [StringLength(150, ErrorMessage = "Tên phim tối đa 150 ký tự.")]
    public string TenPhim { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Thời lượng phải nằm trong khoảng 1–1440 phút.")]
    public int ThoiLuongPhut { get; set; }

    // SQL Server tự đổi giá trị này mỗi lần sửa, dùng để phát hiện hai người cùng sửa một phim.
    public byte[] PhienBan { get; set; } = Array.Empty<byte>();

    // Chuỗi mô tả phim khi cần hiển thị cả đối tượng.
    public override string ToString() => $"{TenPhim} (#{Id}, {ThoiLuongPhut} phút)";
}
