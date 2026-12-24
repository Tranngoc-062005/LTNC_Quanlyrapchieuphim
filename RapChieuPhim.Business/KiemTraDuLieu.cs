using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

// Nhóm tự viết phần kiểm tra dữ liệu nhập. Sai thì ném ArgumentException, form sẽ hiện thông báo.
// Gọi các hàm này trước khi ghi, nên dữ liệu sai không xuống tới CSDL.
internal static class KiemTraDuLieu
{
    internal static void KiemTraPhim(Phim phim)
    {
        KiemTraTen(phim.TenPhim, "tên phim", 150);
        if (phim.ThoiLuongPhut < 1 || phim.ThoiLuongPhut > 1440)
            throw new ArgumentException("Thời lượng phải nằm trong khoảng 1–1440 phút.");
    }

    internal static void KiemTraPhong(Phong phong)
    {
        KiemTraTen(phong.TenPhong, "tên phòng", 60);
        // 26 hàng vì mỗi hàng ghế dùng một chữ cái từ A đến Z.
        if (phong.SoHang < 1 || phong.SoHang > 26)
            throw new ArgumentException("Mỗi phòng có 1–26 hàng ghế.");
        if (phong.SoGheMoiHang < 1 || phong.SoGheMoiHang > 50)
            throw new ArgumentException("Mỗi hàng có 1–50 ghế.");
    }

    internal static void KiemTraVe(Ve ve)
    {
        // Bán trực tiếp không cần tên khách, nên chỉ kiểm tra độ dài.
        if (ve.TenKhach.Length > 100)
            throw new ArgumentException("Tên khách tối đa 100 ký tự.");
        if (ve.GiaVe < 1 || ve.GiaVe > 10000000)
            throw new ArgumentException("Giá vé từ 1 đến 10.000.000 đồng.");
    }

    // Dùng chung cho tên phim và tên phòng: không để trống và không quá dài.
    private static void KiemTraTen(string ten, string loaiTen, int doDaiToiDa)
    {
        if (ten.Length == 0)
            throw new ArgumentException($"Phải nhập {loaiTen}.");
        if (ten.Length > doDaiToiDa)
            throw new ArgumentException($"Độ dài {loaiTen} tối đa {doDaiToiDa} ký tự.");
    }
}
