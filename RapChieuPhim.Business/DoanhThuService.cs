using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService
{
    // Thống kê số vé và doanh thu của từng phim trong khoảng ngày. Ngày null là không giới hạn.
    public async Task<List<DongDoanhThu>> LayDoanhThuAsync(DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc trùng đến ngày.");

        // Bước 1: lấy danh sách phim và các vé đã thu tiền.
        using var dal = moDal();
        var dsPhim = await dal.LayPhimAsync();
        var dsVe = await dal.LayVeDaThuAsync(tuNgay, denNgay);

        // Bước 2: với mỗi phim, duyệt các vé để đếm số vé và cộng tiền.
        var ketQua = new List<DongDoanhThu>();
        foreach (var phim in dsPhim)
        {
            int soVe = 0;
            long tien = 0;
            foreach (var ve in dsVe)
            {
                if (ve.PhimId != phim.Id) continue;
                soVe++;
                tien += ve.GiaVe;
            }
            // Phim chưa bán được vé vẫn có một dòng với số 0.
            ketQua.Add(new DongDoanhThu(phim.Id, phim.TenPhim, soVe, tien));
        }
        return ketQua;
    }

    // Cộng dòng tổng từ bảng doanh thu. Dùng chung cho màn hình và tệp Excel.
    public (int SoVe, long Tien) TinhTong(List<DongDoanhThu> duLieu)
    {
        int soVe = 0;
        long tien = 0;
        foreach (var dong in duLieu)
        {
            soVe += dong.SoVe;
            tien += dong.DoanhThu;
        }
        return (soVe, tien);
    }

    // Lấy lại số liệu theo khoảng ngày rồi ghi ra tệp Excel.
    public async Task XuatDoanhThuAsync(string duongDan, DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        var duLieu = await LayDoanhThuAsync(tuNgay, denNgay);
        var tong = TinhTong(duLieu);
        try
        {
            // ClosedXML chỉ có hàm ghi đồng bộ, nên chạy ở luồng nền để cửa sổ không bị treo.
            await Task.Run(() => XuatExcel.GhiDoanhThu(duongDan, duLieu, tong.SoVe, tong.Tien, tuNgay, denNgay));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Tệp đang mở bằng Excel hoặc thư mục không cho ghi.
            throw new InvalidOperationException("Không ghi được tệp. Hãy đóng tệp nếu đang mở, hoặc chọn thư mục khác.", ex);
        }
    }
}
