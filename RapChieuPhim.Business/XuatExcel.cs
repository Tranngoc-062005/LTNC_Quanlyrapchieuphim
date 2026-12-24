using ClosedXML.Excel;
using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

// Ghi báo cáo doanh thu ra tệp .xlsx. Máy chạy không cần cài Excel.
internal static class XuatExcel
{
    private const int DongTieuDe = 4;

    internal static void GhiDoanhThu(string duongDan, List<DongDoanhThu> duLieu, DateTime? tuNgay, DateTime? denNgay)
    {
        using var tep = new XLWorkbook();
        var trang = tep.Worksheets.Add("Doanh thu");
        trang.Cell(1, 1).Value = "Doanh thu theo phim";
        trang.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(14);
        trang.Cell(2, 1).Value = $"Thu tiền từ {MoTaNgay(tuNgay, "đầu")} đến {MoTaNgay(denNgay, "nay")}";

        trang.Cell(DongTieuDe, 1).Value = "Phim";
        trang.Cell(DongTieuDe, 2).Value = "Vé đã bán";
        trang.Cell(DongTieuDe, 3).Value = "Doanh thu (đồng)";
        trang.Range(DongTieuDe, 1, DongTieuDe, 3).Style.Font.SetBold();

        int dong = DongTieuDe;
        foreach (var phim in duLieu)
        {
            dong++;
            trang.Cell(dong, 1).Value = phim.TenPhim;
            trang.Cell(dong, 2).Value = phim.SoVe;
            trang.Cell(dong, 3).Value = phim.DoanhThu;
        }

        dong++;
        trang.Cell(dong, 1).Value = "Tổng";
        trang.Cell(dong, 2).Value = duLieu.Sum(d => d.SoVe);
        trang.Cell(dong, 3).Value = duLieu.Sum(d => d.DoanhThu);
        trang.Range(dong, 1, dong, 3).Style.Font.SetBold();

        trang.Range(DongTieuDe + 1, 2, dong, 3).Style.NumberFormat.Format = "#,##0";
        trang.Column(1).Width = 45;
        trang.Column(2).Width = 14;
        trang.Column(3).Width = 20;
        tep.SaveAs(duongDan);
    }

    private static string MoTaNgay(DateTime? ngay, string khongGioiHan) =>
        ngay.HasValue ? ngay.Value.ToString("dd/MM/yyyy") : khongGioiHan;
}
