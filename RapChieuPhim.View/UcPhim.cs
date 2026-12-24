using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

// Màn hình quản lý phim: thêm, sửa, xóa, tìm kiếm.
public partial class UcPhim : UcQuanLy
{
    private readonly IRapService dichVu = null!;
    // Phim đang sửa. null nghĩa là đang ở chế độ thêm mới.
    private Phim? dangSua;
    // Từ khóa đang lọc, giữ lại để lọc tiếp sau khi thêm, sửa, xóa.
    private string tuKhoa = "";

    // Phim ở dòng đang chọn trong bảng.
    private Phim? PhimChon => dgvPhim.CurrentRow?.DataBoundItem as Phim;

    // Visual Studio Designer cần constructor không tham số.
    public UcPhim() => InitializeComponent();
    // Constructor mà DI container gọi, dichVu là tầng Business.
    public UcPhim(IRapService dichVu) : this() => this.dichVu = dichVu;

    // Nạp danh sách phim vào bảng và đưa ô nhập về trạng thái thêm mới.
    protected override async Task TaiDuLieuAsync()
    {
        dgvPhim.DataSource = await dichVu.LayPhimAsync(tuKhoa);
        NhapMoi();
    }

    // Đưa ô nhập về chế độ thêm mới.
    private void NhapMoi()
    {
        dangSua = null;
        txtTenPhim.Clear();
        numPhut.Value = 90;
        btnLuu.Text = "Thêm phim";
    }

    // Tìm theo từ khóa đang nhập.
    private async void btnTim_Click(object? sender, EventArgs e)
    {
        tuKhoa = txtTuKhoa.Text;
        await ThucHienAsync(async () =>
        {
            await TaiDuLieuAsync();
            ThongBao($"Tìm thấy {dgvPhim.RowCount} phim.");
        });
    }

    // Xóa điều kiện lọc và hiện lại tất cả.
    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        txtTuKhoa.Clear();
        tuKhoa = "";
        await TaiLaiAsync();
    }

    // Nhấn Enter trong ô tìm kiếm thì xem như bấm nút Tìm.
    private void txtTuKhoa_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim.PerformClick();
    }

    // Bỏ việc đang sửa, nhập phim mới.
    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        NhapMoi();
        txtTenPhim.Focus();
    }

    // Đưa phim đang chọn lên ô nhập để sửa. Chưa ghi gì vào CSDL.
    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (PhimChon is not Phim phim) return;
        dangSua = phim;
        txtTenPhim.Text = phim.TenPhim;
        numPhut.Value = phim.ThoiLuongPhut;
        btnLuu.Text = "Lưu thay đổi";
        txtTenPhim.Focus();
    }

    // Lưu phim: Business tự biết thêm hay sửa dựa vào dangSua.
    private async void btnLuu_Click(object? sender, EventArgs e) =>
        await GhiRoiTaiLaiAsync(
            () => dichVu.LuuPhimAsync(dangSua, txtTenPhim.Text, (int)numPhut.Value), "Đã lưu phim.");

    // Hỏi xác nhận rồi xóa phim đang chọn.
    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        if (PhimChon is not Phim phim || !XacNhan($"Xóa phim “{phim.TenPhim}”?")) return;
        await GhiRoiTaiLaiAsync(() => dichVu.XoaPhimAsync(phim), "Đã xóa phim.");
    }
}
