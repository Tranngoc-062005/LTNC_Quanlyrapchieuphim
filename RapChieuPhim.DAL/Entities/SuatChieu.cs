namespace RapChieuPhim.DAL.Entities;

public class SuatChieu
{
    public int Id { get; set; }
    public int PhimId { get; set; }
    public int PhongId { get; set; }
    public DateTime BatDau { get; set; }
    public DateTime KetThuc { get; set; }
}
