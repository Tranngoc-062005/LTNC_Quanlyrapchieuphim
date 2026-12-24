using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService
{
    public async Task<List<DongDoanhThu>> LayDoanhThuAsync(DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc trùng đến ngày.");
        using var dal = moDal();
        return await dal.LayDoanhThuAsync(tuNgay, denNgay);
    }

    public async Task XuatDoanhThuAsync(string duongDan, DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        var duLieu = await LayDoanhThuAsync(tuNgay, denNgay);
        try
        {
            // ClosedXML chỉ có hàm ghi đồng bộ, nên chạy ở luồng nền để cửa sổ không bị treo.
            await Task.Run(() => XuatExcel.GhiDoanhThu(duongDan, duLieu, tuNgay, denNgay));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Không ghi được tệp. Hãy đóng tệp nếu đang mở, hoặc chọn thư mục khác.", ex);
        }
    }
}
