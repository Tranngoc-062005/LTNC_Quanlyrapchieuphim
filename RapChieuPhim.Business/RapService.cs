using RapChieuPhim.DAL;

namespace RapChieuPhim.Business;

// Phần dùng chung. Mỗi chức năng nằm ở PhimService, PhongService, LichChieuService, QuayVeService, DoanhThuService.
public sealed partial class RapService : IRapService
{
    private readonly Func<IRapDal> moDal;

    public RapService(Func<IRapDal> moDal) => this.moDal = moDal;

    public async Task KhoiTaoAsync()
    {
        using var dal = moDal();
        await dal.KhoiTaoAsync();
    }
}
