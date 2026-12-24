using RapChieuPhim.DAL;

namespace RapChieuPhim.Business;

// Lớp nghiệp vụ: kiểm tra dữ liệu, áp dụng quy tắc và quyết định phạm vi giao dịch.
// Lớp được chia thành nhiều tệp bằng từ khóa partial, đây là phần dùng chung. Mỗi chức năng nằm ở PhimService, PhongService, LichChieuService, QuayVeService, DoanhThuService.
public sealed partial class RapService : IRapService
{
    // Hàm tạo một DAL mới. Mỗi thao tác mở DAL riêng và đóng ngay khi xong.
    private readonly Func<IRapDal> moDal;

    // DI container truyền moDal vào đây.
    public RapService(Func<IRapDal> moDal) => this.moDal = moDal;

    // Chuẩn bị CSDL khi mở ứng dụng.
    public async Task KhoiTaoAsync()
    {
        using var dal = moDal();
        await dal.KhoiTaoAsync();
    }
}
