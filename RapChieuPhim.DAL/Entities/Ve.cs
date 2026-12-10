namespace RapChieuPhim.DAL.Entities;

public class Ve
{
    public int Id { get; set; }
    public int SuatChieuId { get; set; }
    public int GheId { get; set; }
    public int GiaVe { get; set; }
    public string TenKhach { get; set; } = string.Empty;
}
