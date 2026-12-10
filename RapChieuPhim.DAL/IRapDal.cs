using Microsoft.EntityFrameworkCore.Storage;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.DAL;

public interface IRapDal : IDisposable
{
    Task KhoiTaoAsync();
    Task<IDbContextTransaction> MoGiaoDichAsync();
    Task<List<Phim>> LayPhimAsync();
    Task<List<Phong>> LayPhongAsync();
    Task<List<Ghe>> LayGheAsync(int phongId);
    Task<List<DongLichChieu>> LayLichAsync();
    Task<Phim?> TimPhimAsync(int id);
    Task<bool> CoPhongAsync(int phongId);
    Task<bool> DaXepLichAsync(int phimId);
    Task<bool> TrungLichAsync(int phongId, DateTime batDau, DateTime ketThuc);
    Task LuuPhimAsync(Phim phim);
    Task XoaPhimAsync(Phim phim);
    Task ThemPhongAsync(Phong phong, List<string> kyHieuGhe);
    Task ThemSuatAsync(SuatChieu suat);
    Task<SuatChieu?> TimSuatAsync(int id);
    Task<bool> GheThuocPhongAsync(int gheId, int phongId);
    Task<Ve?> TimVeAsync(int suatId, int gheId);
    Task<bool> DaThuTienAsync(int veId);
    Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId);
    Task ThemVeAsync(Ve ve);
    Task ThuTienAsync(int veId, DateTime lucThu);
    Task XoaDatAsync(Ve ve);
    Task<List<DongDoanhThu>> LayDoanhThuAsync();
}
