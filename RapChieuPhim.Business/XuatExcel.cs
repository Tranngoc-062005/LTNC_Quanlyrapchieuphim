using ClosedXML.Excel;
using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

// Ghi báo cáo doanh thu ra tệp .xlsx. Máy chạy không cần cài Excel.
internal static class XuatExcel
{
    // Dòng chứa tên cột. Ba dòng phía trên dành cho tên báo cáo và khoảng ngày.
    private const int DongTieuDe = 4;

    // Ghi bảng doanh thu và dòng tổng vào tệp duongDan.
    internal static void GhiDoanhThu(string duongDan, List<DongDoanhThu> duLieu, int tongVe, long tongTien,
        DateTime? tuNgay, DateTime? denNgay)
    {
        using var tep = new XLWorkbook();
        var trang = tep.Worksheets.Add("Doanh thu");
        // Tên báo cáo và khoảng ngày.
        trang.Cell(1, 1).Value = "Doanh thu theo phim";
        trang.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(14);
        trang.Cell(2, 1).Value = $"Thu tiền từ {MoTaNgay(tuNgay, "đầu")} đến {MoTaNgay(denNgay, "nay")}";

        // Tên các cột.
        trang.Cell(DongTieuDe, 1).Value = "Phim";
        trang.Cell(DongTieuDe, 2).Value = "Vé đã bán";
        trang.Cell(DongTieuDe, 3).Value = "Doanh thu (đồng)";
        trang.Range(DongTieuDe, 1, DongTieuDe, 3).Style.Font.SetBold();

        // Mỗi phim một dòng.
        int dong = DongTieuDe;
        foreach (var phim in duLieu)
        {
            dong++;
            trang.Cell(dong, 1).Value = phim.TenPhim;
            trang.Cell(dong, 2).Value = phim.SoVe;
            trang.Cell(dong, 3).Value = phim.DoanhThu;
        }

        // Dòng tổng ở cuối bảng.
        dong++;
        trang.Cell(dong, 1).Value = "Tổng";
        trang.Cell(dong, 2).Value = tongVe;
        trang.Cell(dong, 3).Value = tongTien;
        trang.Range(dong, 1, dong, 3).Style.Font.SetBold();

        // Định dạng số có dấu phân cách hàng nghìn và chỉnh độ rộng cột.
        trang.Range(DongTieuDe + 1, 2, dong, 3).Style.NumberFormat.Format = "#,##0";
        trang.Column(1).Width = 45;
        trang.Column(2).Width = 14;
        trang.Column(3).Width = 20;
        tep.SaveAs(duongDan);
    }

    // Đổi ngày thành chữ để in ra báo cáo.
    private static string MoTaNgay(DateTime? ngay, string khongGioiHan) =>
        ngay.HasValue ? ngay.Value.ToString("dd/MM/yyyy") : khongGioiHan;
}
