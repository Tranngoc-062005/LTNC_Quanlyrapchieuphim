using System.ComponentModel.DataAnnotations;

namespace RapChieuPhim.Entities;

public class Phim
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Phải nhập tên phim.")]
    [StringLength(150, ErrorMessage = "Tên phim tối đa 150 ký tự.")]
    public string TenPhim { get; set; } = string.Empty;

    [Range(1, 1440, ErrorMessage = "Thời lượng phải nằm trong khoảng 1–1440 phút.")]
    public int ThoiLuongPhut { get; set; }

    public byte[] PhienBan { get; set; } = Array.Empty<byte>();

    public override string ToString() => $"{TenPhim} (#{Id}, {ThoiLuongPhut} phút)";
}
