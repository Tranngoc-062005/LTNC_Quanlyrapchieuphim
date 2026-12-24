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
}
