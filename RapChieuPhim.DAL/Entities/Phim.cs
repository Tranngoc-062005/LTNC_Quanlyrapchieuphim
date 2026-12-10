namespace RapChieuPhim.DAL.Entities;

public class Phim
{
    public int Id { get; set; }
    public string TenPhim { get; set; } = string.Empty;
    public int ThoiLuongPhut { get; set; }
    public byte[] PhienBan { get; set; } = Array.Empty<byte>();

    public override string ToString() => $"{TenPhim} (#{Id}, {ThoiLuongPhut} phút)";
}
