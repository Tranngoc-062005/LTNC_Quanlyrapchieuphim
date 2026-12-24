using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

public partial class UcPhong : UcQuanLy
{
    private readonly IRapService dichVu = null!;
    private Phong? dangSua;
    private string tuKhoa = "";

    private Phong? PhongChon => dgvPhong.CurrentRow?.DataBoundItem as Phong;

    // Visual Studio Designer cần constructor không tham số.
    public UcPhong() => InitializeComponent();
    public UcPhong(IRapService dichVu) : this() => this.dichVu = dichVu;

    protected override async Task TaiDuLieuAsync()
    {
        dgvPhong.DataSource = await dichVu.LayPhongAsync(tuKhoa);
        NhapMoi();
    }

    private void NhapMoi()
    {
        dangSua = null;
        txtTenPhong.Clear();
        numHang.Value = 3;
        numGhe.Value = 8;
        numHang.Enabled = numGhe.Enabled = true;
        btnLuu.Text = "Tạo phòng";
    }

    private async void btnTim_Click(object? sender, EventArgs e)
    {
        tuKhoa = txtTuKhoa.Text;
        await ThucHienAsync(async () =>
        {
            await TaiDuLieuAsync();
            ThongBao($"Tìm thấy {dgvPhong.RowCount} phòng.");
        });
    }

    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        txtTuKhoa.Clear();
        tuKhoa = "";
        await TaiLaiAsync();
    }

    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        NhapMoi();
        txtTenPhong.Focus();
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (PhongChon is not Phong phong) return;
        dangSua = phong;
        txtTenPhong.Text = phong.TenPhong;
        numHang.Value = phong.SoHang;
        numGhe.Value = phong.SoGheMoiHang;
        // Danh sách ghế đã tạo theo kích thước cũ, nên chỉ cho đổi tên.
        numHang.Enabled = numGhe.Enabled = false;
        btnLuu.Text = "Lưu tên mới";
        txtTenPhong.Focus();
    }

    private async void btnLuu_Click(object? sender, EventArgs e)
    {
        if (dangSua is Phong phong)
            await GhiRoiTaiLaiAsync(
                () => dichVu.DoiTenPhongAsync(phong.Id, txtTenPhong.Text), "Đã đổi tên phòng.");
        else
            await GhiRoiTaiLaiAsync(
                () => dichVu.TaoPhongAsync(txtTenPhong.Text, (int)numHang.Value, (int)numGhe.Value),
                "Đã tạo phòng và danh sách ghế.");
    }

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        if (PhongChon is not Phong phong) return;
        int soGhe = phong.SoHang * phong.SoGheMoiHang;
        if (!XacNhan($"Xóa phòng “{phong.TenPhong}” cùng {soGhe} ghế?")) return;
        await GhiRoiTaiLaiAsync(() => dichVu.XoaPhongAsync(phong.Id), "Đã xóa phòng và ghế.");
    }

    private async void btnXemGhe_Click(object? sender, EventArgs e)
    {
        if (PhongChon is not Phong phong) return;
        await ThucHienAsync(async () =>
        {
            var ghe = await dichVu.LayGheAsync(phong.Id);
            using var form = new FrmSoDoGhe(phong, ghe);
            UseWaitCursor = false;
            form.ShowDialog(this);
        });
    }
}
