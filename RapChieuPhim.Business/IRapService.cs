using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public interface IRapService
{
    Task KhoiTaoAsync();

    // Phim
    Task<List<Phim>> LayPhimAsync(string tuKhoa = "");
    Task LuuPhimAsync(Phim? banGoc, string ten, int soPhut);
    Task XoaPhimAsync(Phim phim);

    // Phòng và ghế
    Task<List<Phong>> LayPhongAsync(string tuKhoa = "");
    Task<List<Ghe>> LayGheAsync(int phongId);
    Task TaoPhongAsync(string ten, int soHang, int soGheMoiHang);
    Task DoiTenPhongAsync(int phongId, string tenMoi);
    Task XoaPhongAsync(int phongId);

    // Lịch chiếu
    Task<List<DongLichChieu>> LayLichAsync(DateTime? ngay = null, string tenPhim = "");
    Task XepSuatAsync(int phimId, int phongId, DateTime batDau);
    Task SuaSuatAsync(int suatId, int phimId, int phongId, DateTime batDau);
    Task XoaSuatAsync(int suatId);

    // Đặt vé, bán vé
    Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId);
    Task GhiNhanVeAsync(int suatId, int gheId, int? veDangHien,
        ThaoTacVe thaoTac, string tenKhach, int giaVe);

    // Doanh thu
    Task<List<DongDoanhThu>> LayDoanhThuAsync(DateTime? tuNgay = null, DateTime? denNgay = null);
    Task XuatDoanhThuAsync(string duongDan, DateTime? tuNgay = null, DateTime? denNgay = null);
}
