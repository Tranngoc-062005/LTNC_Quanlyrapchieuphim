using RapChieuPhim.Entities;

namespace RapChieuPhim.Business;

// Ba thao tác trên một ghế: đặt giữ chỗ, bán thu tiền, hủy đặt.
public enum ThaoTacVe { Dat, Ban, HuyDat }

public sealed partial class RapService
{
    // Lấy các ghế của suất kèm trạng thái để hiển thị ở quầy.
    public async Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId)
    {
        using var dal = moDal();
        return await dal.LayGheTheoSuatAsync(suatId);
    }

    // Đặt, bán hoặc hủy đặt một ghế. Tất cả nằm trong một giao dịch: lỗi ở đâu thì hoàn tác toàn bộ.
    // veDangHien là mã vé mà màn hình đang thấy, dùng để phát hiện quầy khác vừa thay đổi ghế.
    public async Task GhiNhanVeAsync(int suatId, int gheId, int? veDangHien,
        ThaoTacVe thaoTac, string tenKhach, int giaVe)
    {
        if (thaoTac != ThaoTacVe.Dat && thaoTac != ThaoTacVe.Ban && thaoTac != ThaoTacVe.HuyDat)
            throw new ArgumentException("Thao tác vé không hợp lệ.");

        // Bước 1: mở giao dịch và kiểm tra suất, ghế.
        using var dal = moDal();
        await using var transaction = await dal.MoGiaoDichAsync();
        var suat = await dal.TimSuatAsync(suatId)
            ?? throw new InvalidOperationException("Không tìm thấy suất chiếu.");
        if (!await dal.GheThuocPhongAsync(gheId, suat.PhongId))
            throw new InvalidOperationException("Ghế thuộc phòng khác.");

        // Bước 2: đọc lại vé mới nhất. Khác với màn hình nghĩa là quầy khác đã thao tác trước.
        var ve = await dal.TimVeAsync(suatId, gheId);
        if (ve?.Id != veDangHien)
            throw new InvalidOperationException("Thông tin ghế vừa thay đổi. Hãy tải lại danh sách ghế.");
        if (ve != null && await dal.DaThuTienAsync(ve.Id))
            throw new InvalidOperationException("Ghế này đã bán vé.");

        // Bước 3: thực hiện thao tác.
        if (thaoTac == ThaoTacVe.HuyDat)
        {
            if (ve == null) throw new InvalidOperationException("Ghế hiện đang trống.");
            await dal.XoaDatAsync(ve);
        }
        else
        {
            var bayGio = DateTime.Now;
            if (bayGio >= suat.BatDau)
                throw new InvalidOperationException("Suất chiếu đã bắt đầu.");
            if (ve == null)
            {
                // Ghế trống: tạo vé mới.
                tenKhach = XuLyChuoi.CatKhoangTrang(tenKhach);
                if (thaoTac == ThaoTacVe.Dat && tenKhach.Length == 0)
                    throw new ArgumentException("Nhập tên khách để giữ ghế.");
                ve = new Ve { SuatChieuId = suatId, GheId = gheId, GiaVe = giaVe, TenKhach = tenKhach };
                KiemTraDuLieu.KiemTraVe(ve);
                await dal.ThemVeAsync(ve);
            }
            else if (thaoTac == ThaoTacVe.Dat)
                throw new InvalidOperationException("Ghế đã có khách đặt.");

            // Bán thì ghi thêm khoản thu. Ghế đã đặt giữ nguyên tên và giá của vé cũ.
            if (thaoTac == ThaoTacVe.Ban)
                await dal.ThuTienAsync(ve.Id, bayGio);
        }

        // Bước 4: xác nhận. Chưa tới dòng này thì mọi thay đổi ở trên đều bị hoàn tác.
        await transaction.CommitAsync();
    }
}
