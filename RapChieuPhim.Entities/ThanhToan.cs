namespace RapChieuPhim.Entities;

// Lớp thực thể ThanhToan: khoản tiền đã thu của một vé.
public class ThanhToan
{
    // Vừa là khóa chính vừa là khóa ngoại, nên một vé chỉ thu tiền được một lần.
    public int VeId { get; set; }
    public DateTime LucThu { get; set; }
}
