using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

public partial class UcLichChieu : UcQuanLy
{
    private readonly IRapService dichVu = null!;
    private DongLichChieu? dangSua;
    private DateTime? locNgay;
    private string locPhim = "";

    private DongLichChieu? SuatChon => dgvLich.CurrentRow?.DataBoundItem as DongLichChieu;

    // Visual Studio Designer cần constructor không tham số.
    public UcLichChieu()
    {
        InitializeComponent();
        dtpBatDau.Value = DateTime.Today.AddDays(1).AddHours(18);
    }

    public UcLichChieu(IRapService dichVu) : this() => this.dichVu = dichVu;

    protected override async Task TaiDuLieuAsync()
    {
        int? phimCu = (cboPhim.SelectedItem as Phim)?.Id;
        int? phongCu = (cboPhong.SelectedItem as Phong)?.Id;
        var phim = await dichVu.LayPhimAsync();
        var phong = await dichVu.LayPhongAsync();
        dgvLich.DataSource = await dichVu.LayLichAsync(locNgay, locPhim);

        cboPhim.DataSource = phim;
        cboPhong.DataSource = phong;
        if (phim.Exists(p => p.Id == phimCu)) cboPhim.SelectedValue = phimCu!.Value;
        if (phong.Exists(p => p.Id == phongCu)) cboPhong.SelectedValue = phongCu!.Value;
        NhapMoi();
    }

    private void NhapMoi()
    {
        dangSua = null;
        btnLuu.Text = "Thêm suất chiếu";
    }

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

    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        dtpLocNgay.Checked = false;
        txtTuKhoa.Clear();
        locNgay = null;
        locPhim = "";
        await TaiLaiAsync();
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e) => NhapMoi();

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (SuatChon is not DongLichChieu suat) return;
        dangSua = suat;
        cboPhim.SelectedValue = suat.PhimId;
        cboPhong.SelectedValue = suat.PhongId;
        dtpBatDau.Value = suat.BatDau;
        btnLuu.Text = "Lưu thay đổi";
    }

    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await GhiRoiTaiLaiAsync(() =>
        {
            if (cboPhim.SelectedItem is not Phim phim || cboPhong.SelectedItem is not Phong phong)
                throw new InvalidOperationException("Hãy tạo ít nhất một phim và một phòng trước khi xếp suất.");
            return dangSua == null
                ? dichVu.XepSuatAsync(phim.Id, phong.Id, dtpBatDau.Value)
                : dichVu.SuaSuatAsync(dangSua.Id, phim.Id, phong.Id, dtpBatDau.Value);
        }, "Đã lưu suất chiếu.");

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        if (SuatChon is not DongLichChieu suat) return;
        if (!XacNhan($"Xóa suất “{suat.TenPhim}” lúc {suat.BatDau:HH:mm dd/MM/yyyy} ở {suat.TenPhong}?")) return;
        await GhiRoiTaiLaiAsync(() => dichVu.XoaSuatAsync(suat.Id), "Đã xóa suất chiếu.");
    }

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
