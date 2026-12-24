using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

public sealed partial class RapService
{
    public async Task<List<DongLichChieu>> LayLichAsync(DateTime? ngay = null, string tenPhim = "")
    {
        using var dal = moDal();
        return await dal.LayLichAsync(ngay, tenPhim.Trim());
    }

    public Task XepSuatAsync(int phimId, int phongId, DateTime batDau) =>
        LuuSuatAsync(0, phimId, phongId, batDau);

    public Task SuaSuatAsync(int suatId, int phimId, int phongId, DateTime batDau) =>
        LuuSuatAsync(suatId, phimId, phongId, batDau);

    // suatId = 0 là thêm mới. Kiểm tra trùng và ghi nằm trong cùng một giao dịch.
    private async Task LuuSuatAsync(int suatId, int phimId, int phongId, DateTime batDau)
    {
        batDau = new DateTime(batDau.Year, batDau.Month, batDau.Day, batDau.Hour, batDau.Minute, 0);
        if (batDau <= DateTime.Now)
            throw new InvalidOperationException("Giờ bắt đầu phải ở tương lai.");

        using var dal = moDal();
        await using var transaction = await dal.MoGiaoDichAsync();
        if (suatId != 0)
            await BaoDamSuatChuaCoVeAsync(dal, suatId, "sửa");
        var phim = await dal.TimPhimAsync(phimId)
            ?? throw new InvalidOperationException("Phim không còn trong danh sách.");
        if (await dal.TimPhongAsync(phongId) == null)
            throw new InvalidOperationException("Phòng không còn trong danh sách.");

        DateTime ketThuc = batDau.AddMinutes(phim.ThoiLuongPhut);
        if (await dal.TrungLichAsync(phongId, batDau, ketThuc, suatId))
            throw new InvalidOperationException("Phòng đã có suất chiếu trong khoảng giờ này.");

        await dal.LuuSuatAsync(new SuatChieu
        {
            Id = suatId, PhimId = phimId, PhongId = phongId, BatDau = batDau, KetThuc = ketThuc
        });
        await transaction.CommitAsync();
    }

    public async Task XoaSuatAsync(int suatId)
    {
        using var dal = moDal();
        await using var transaction = await dal.MoGiaoDichAsync();
        var suat = await BaoDamSuatChuaCoVeAsync(dal, suatId, "xóa");
        await dal.XoaSuatAsync(suat);
        await transaction.CommitAsync();
    }

    private static async Task<SuatChieu> BaoDamSuatChuaCoVeAsync(DAL.IRapDal dal, int suatId, string thaoTac)
    {
        var suat = await dal.TimSuatAsync(suatId)
            ?? throw new InvalidOperationException("Suất chiếu không còn trong danh sách.");
        if (await dal.SuatCoVeAsync(suatId))
            throw new InvalidOperationException($"Suất đã có vé đặt hoặc bán nên không thể {thaoTac}.");
        return suat;
    }
}
