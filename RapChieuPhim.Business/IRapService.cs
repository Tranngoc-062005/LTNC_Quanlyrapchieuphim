using RapChieuPhim.DAL;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.Business;

public interface IRapService
{
    Task KhoiTaoAsync();
    Task<List<Phim>> LayPhimAsync();
    Task<List<Phong>> LayPhongAsync();
    Task<List<Ghe>> LayGheAsync(int phongId);
    Task<List<DongLichChieu>> LayLichAsync();
    Task LuuPhimAsync(Phim? banGoc, string ten, int soPhut);
    Task XoaPhimAsync(Phim phim);
    Task TaoPhongAsync(string ten, int soHang, int soGheMoiHang);
    Task XepSuatAsync(int phimId, int phongId, DateTime batDau);
    Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId);
    Task<List<DongDoanhThu>> LayDoanhThuAsync();
    Task GhiNhanVeAsync(int suatId, int gheId, int? veDangHien,
        ThaoTacVe thaoTac, string tenKhach, int giaVe);
}
