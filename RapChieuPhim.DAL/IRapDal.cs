using Microsoft.EntityFrameworkCore.Storage;
using RapChieuPhim.Entities;

namespace RapChieuPhim.DAL;

// Hợp đồng của tầng DAL: những việc đọc, ghi dữ liệu mà Business được phép gọi.
// Business chỉ biết interface này, không biết lớp cài đặt (Dependency Injection).
public interface IRapDal : IDisposable
{
    Task KhoiTaoAsync();
    Task<IDbContextTransaction> MoGiaoDichAsync();

    // Phim
    Task<List<Phim>> LayPhimAsync(string tuKhoa = "");
    Task<Phim?> TimPhimAsync(int id);
    Task<bool> DaXepLichAsync(int phimId);
    Task LuuPhimAsync(Phim phim);
    Task XoaPhimAsync(Phim phim);

    // Phòng và ghế
    Task<List<Phong>> LayPhongAsync(string tuKhoa = "");
    Task<List<Ghe>> LayGheAsync(int phongId);
    Task<Phong?> TimPhongAsync(int id);
    Task<bool> PhongCoSuatAsync(int phongId);
    Task ThemPhongAsync(Phong phong, List<string> kyHieuGhe);
    Task SuaPhongAsync(Phong phong);
    Task XoaPhongAsync(Phong phong);

    // Lịch chiếu
    Task<List<DongLichChieu>> LayLichAsync(DateTime? ngay = null, string tenPhim = "");
    Task<SuatChieu?> TimSuatAsync(int id);
    Task<bool> TrungLichAsync(int phongId, DateTime batDau, DateTime ketThuc, int boQuaSuatId = 0);
    Task<bool> SuatCoVeAsync(int suatId);
    Task LuuSuatAsync(SuatChieu suat);
    Task XoaSuatAsync(SuatChieu suat);

    // Đặt vé, bán vé
    Task<bool> GheThuocPhongAsync(int gheId, int phongId);
    Task<Ve?> TimVeAsync(int suatId, int gheId);
    Task<bool> DaThuTienAsync(int veId);
    Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId);
    Task ThemVeAsync(Ve ve);
    Task ThuTienAsync(int veId, DateTime lucThu);
    Task XoaDatAsync(Ve ve);

    // Doanh thu
    Task<List<VeDaThu>> LayVeDaThuAsync(DateTime? tuNgay = null, DateTime? denNgay = null);
}
