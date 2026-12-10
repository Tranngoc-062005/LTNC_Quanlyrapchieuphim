using RapChieuPhim.DAL;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.Business;

public enum ThaoTacVe { Dat, Ban, HuyDat }

public sealed partial class RapService
{
    public async Task<List<DongGhe>> LayGheTheoSuatAsync(int suatId)
    {
        using var dal = moDal();
        return await dal.LayGheTheoSuatAsync(suatId);
    }

    public async Task<List<DongDoanhThu>> LayDoanhThuAsync()
    {
        using var dal = moDal();
        return await dal.LayDoanhThuAsync();
    }

    public async Task GhiNhanVeAsync(int suatId, int gheId, int? veDangHien,
        ThaoTacVe thaoTac, string tenKhach, int giaVe)
    {
        if (!Enum.IsDefined(thaoTac)) throw new ArgumentException("Thao tác vé không hợp lệ.");
        using var dal = moDal();
        await using var transaction = await dal.MoGiaoDichAsync();
        var suat = await dal.TimSuatAsync(suatId)
            ?? throw new InvalidOperationException("Không tìm thấy suất chiếu.");
        if (!await dal.GheThuocPhongAsync(gheId, suat.PhongId))
            throw new InvalidOperationException("Ghế thuộc phòng khác.");
        var ve = await dal.TimVeAsync(suatId, gheId);
        if (ve?.Id != veDangHien)
            throw new InvalidOperationException("Thông tin ghế vừa thay đổi. Hãy tải lại danh sách ghế.");
        if (ve != null && await dal.DaThuTienAsync(ve.Id))
            throw new InvalidOperationException("Ghế này đã bán vé.");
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
                tenKhach = tenKhach.Trim();
                if (thaoTac == ThaoTacVe.Dat && tenKhach.Length == 0)
                    throw new ArgumentException("Nhập tên khách để giữ ghế.");
                if (tenKhach.Length > 100 || giaVe < 1 || giaVe > 10000000)
                    throw new ArgumentException("Tên khách tối đa 100 ký tự. Giá vé từ 1 đến 10.000.000 đồng.");
                ve = new Ve { SuatChieuId = suatId, GheId = gheId, GiaVe = giaVe, TenKhach = tenKhach };
                await dal.ThemVeAsync(ve);
            }
            else if (thaoTac == ThaoTacVe.Dat)
                throw new InvalidOperationException("Ghế đã có khách đặt.");

            if (thaoTac == ThaoTacVe.Ban)
                await dal.ThuTienAsync(ve.Id, bayGio);
        }
        await transaction.CommitAsync();
    }
}
