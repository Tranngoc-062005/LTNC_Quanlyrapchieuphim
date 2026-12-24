using System.ComponentModel.DataAnnotations;

namespace RapChieuPhim.Entities;

public class Ve
{
    public int Id { get; set; }
    public int SuatChieuId { get; set; }
    public int GheId { get; set; }

    [Range(1, 10000000, ErrorMessage = "Giá vé từ 1 đến 10.000.000 đồng.")]
    public int GiaVe { get; set; }

    // Bán trực tiếp không cần tên khách nên không đặt [Required].
    [StringLength(100, ErrorMessage = "Tên khách tối đa 100 ký tự.")]
    public string TenKhach { get; set; } = string.Empty;
}
