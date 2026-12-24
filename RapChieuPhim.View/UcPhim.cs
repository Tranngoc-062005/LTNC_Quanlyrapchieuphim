using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

public partial class UcPhim : UcQuanLy
{
    private readonly IRapService dichVu = null!;
    private Phim? dangSua;
    private string tuKhoa = "";

    private Phim? PhimChon => dgvPhim.CurrentRow?.DataBoundItem as Phim;

    // Visual Studio Designer cần constructor không tham số.
    public UcPhim() => InitializeComponent();
    public UcPhim(IRapService dichVu) : this() => this.dichVu = dichVu;

    protected override async Task TaiDuLieuAsync()
    {
        dgvPhim.DataSource = await dichVu.LayPhimAsync(tuKhoa);
        NhapMoi();
    }

    private void NhapMoi()
    {
        dangSua = null;
        txtTenPhim.Clear();
        numPhut.Value = 90;
        btnLuu.Text = "Thêm phim";
    }

    private async void btnTim_Click(object? sender, EventArgs e)
    {
        tuKhoa = txtTuKhoa.Text;
        await ThucHienAsync(async () =>
        {
            await TaiDuLieuAsync();
            ThongBao($"Tìm thấy {dgvPhim.RowCount} phim.");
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
        txtTenPhim.Focus();
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (PhimChon is not Phim phim) return;
        dangSua = phim;
        txtTenPhim.Text = phim.TenPhim;
        numPhut.Value = phim.ThoiLuongPhut;
        btnLuu.Text = "Lưu thay đổi";
        txtTenPhim.Focus();
    }

    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await GhiRoiTaiLaiAsync(
            () => dichVu.LuuPhimAsync(dangSua, txtTenPhim.Text, (int)numPhut.Value), "Đã lưu phim.");

    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        if (PhimChon is not Phim phim || !XacNhan($"Xóa phim “{phim.TenPhim}”?")) return;
        await GhiRoiTaiLaiAsync(() => dichVu.XoaPhimAsync(phim), "Đã xóa phim.");
    }
}
