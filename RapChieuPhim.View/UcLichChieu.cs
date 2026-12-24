using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

// Màn hình lịch chiếu: xếp, sửa, xóa, lọc suất và mở quầy vé.
public partial class UcLichChieu : UcQuanLy
{
    private readonly IRapService dichVu = null!;
    // Suất đang sửa. null nghĩa là đang ở chế độ thêm mới.
    private DongLichChieu? dangSua;
    // Điều kiện lọc đang áp dụng. locNgay = null là không lọc theo ngày.
    private DateTime? locNgay;
    private string locPhim = "";

    // Suất ở dòng đang chọn trong bảng.
    private DongLichChieu? SuatChon => dgvLich.CurrentRow?.DataBoundItem as DongLichChieu;

    // Visual Studio Designer cần constructor không tham số.
    public UcLichChieu()
    {
        InitializeComponent();
        // Gợi ý 18 giờ ngày mai, vì không được xếp suất ở quá khứ.
        dtpBatDau.Value = DateTime.Today.AddDays(1).AddHours(18);
    }

    // Constructor mà DI container gọi, dichVu là tầng Business.
    public UcLichChieu(IRapService dichVu) : this() => this.dichVu = dichVu;

    // Nạp lịch chiếu và hai hộp chọn phim, phòng.
    protected override async Task TaiDuLieuAsync()
    {
        // Nhớ phim và phòng đang chọn để chọn lại sau khi nạp.
        int? phimCu = (cboPhim.SelectedItem as Phim)?.Id;
        int? phongCu = (cboPhong.SelectedItem as Phong)?.Id;
        var phim = await dichVu.LayPhimAsync();
        var phong = await dichVu.LayPhongAsync();
        dgvLich.DataSource = await dichVu.LayLichAsync(locNgay, locPhim);

        cboPhim.DataSource = phim;
        cboPhong.DataSource = phong;
        // Chỉ chọn lại nếu phim, phòng đó vẫn còn trong danh sách.
        foreach (var p in phim)
            if (p.Id == phimCu) cboPhim.SelectedValue = p.Id;
        foreach (var p in phong)
            if (p.Id == phongCu) cboPhong.SelectedValue = p.Id;
        NhapMoi();
    }

    // Đưa màn hình về chế độ thêm suất mới.
    private void NhapMoi()
    {
        dangSua = null;
        btnLuu.Text = "Thêm suất chiếu";
    }

    // Tìm theo từ khóa đang nhập.
    private async void btnTim_Click(object? sender, EventArgs e)
    {
        // DateTimePicker có ô đánh dấu: chưa đánh dấu nghĩa là không lọc theo ngày.
        locNgay = dtpLocNgay.Checked ? dtpLocNgay.Value.Date : null;
        locPhim = txtTuKhoa.Text;
        await ThucHienAsync(async () =>
        {
            await TaiDuLieuAsync();
            ThongBao($"Tìm thấy {dgvLich.RowCount} suất chiếu.");
        });
    }

    // Xóa điều kiện lọc và hiện lại tất cả.
    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        dtpLocNgay.Checked = false;
        txtTuKhoa.Clear();
        locNgay = null;
        locPhim = "";
        await TaiLaiAsync();
    }

    // Nhấn Enter trong ô tìm kiếm thì xem như bấm nút Tìm.
    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    // Bỏ việc đang sửa.
    private void btnNhapMoi_Click(object? sender, EventArgs e) => NhapMoi();

    // Đưa suất đang chọn lên các ô nhập để sửa.
    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (SuatChon is not DongLichChieu suat) return;
        dangSua = suat;
        cboPhim.SelectedValue = suat.PhimId;
        cboPhong.SelectedValue = suat.PhongId;
        dtpBatDau.Value = suat.BatDau;
        btnLuu.Text = "Lưu thay đổi";
    }

    // Thêm hoặc sửa suất. Việc kiểm tra trùng giờ do Business làm.
    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await GhiRoiTaiLaiAsync(() =>
        {
            if (cboPhim.SelectedItem is not Phim phim || cboPhong.SelectedItem is not Phong phong)
                throw new InvalidOperationException("Hãy tạo ít nhất một phim và một phòng trước khi xếp suất.");
            return dangSua == null
                ? dichVu.XepSuatAsync(phim.Id, phong.Id, dtpBatDau.Value)
                : dichVu.SuaSuatAsync(dangSua.Id, phim.Id, phong.Id, dtpBatDau.Value);
        }, "Đã lưu suất chiếu.");

    // Hỏi xác nhận rồi xóa suất đang chọn.
    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        if (SuatChon is not DongLichChieu suat) return;
        if (!XacNhan($"Xóa suất “{suat.TenPhim}” lúc {suat.BatDau:HH:mm dd/MM/yyyy} ở {suat.TenPhong}?")) return;
        await GhiRoiTaiLaiAsync(() => dichVu.XoaSuatAsync(suat.Id), "Đã xóa suất chiếu.");
    }

    // Mở quầy vé cho suất đang chọn.
    private void btnQuayVe_Click(object? sender, EventArgs e)
    {
        if (SuatChon is not DongLichChieu suat)
        {
            ThongBao("Chọn một suất trong bảng lịch để mở quầy vé.");
            return;
        }
        using var quay = new FrmQuayVe(dichVu, suat);
        quay.ShowDialog(this);
    }
}
