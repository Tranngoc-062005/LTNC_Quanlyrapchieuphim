using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

// Màn hình quản lý phòng: tạo phòng kèm ghế, đổi tên, xóa, tìm, xem sơ đồ ghế.
public partial class UcPhong : UcQuanLy
{
    private readonly IRapService dichVu = null!;
    // Phòng đang đổi tên. null nghĩa là đang ở chế độ tạo mới.
    private Phong? dangSua;
    // Từ khóa đang lọc.
    private string tuKhoa = "";

    // Phòng ở dòng đang chọn trong bảng.
    private Phong? PhongChon => dgvPhong.CurrentRow?.DataBoundItem as Phong;

    // Visual Studio Designer cần constructor không tham số.
    public UcPhong() => InitializeComponent();
    // Constructor mà DI container gọi, dichVu là tầng Business.
    public UcPhong(IRapService dichVu) : this() => this.dichVu = dichVu;

    // Nạp danh sách phòng vào bảng.
    protected override async Task TaiDuLieuAsync()
    {
        dgvPhong.DataSource = await dichVu.LayPhongAsync(tuKhoa);
        NhapMoi();
    }

    // Đưa ô nhập về chế độ tạo phòng mới.
    private void NhapMoi()
    {
        dangSua = null;
        txtTenPhong.Clear();
        numHang.Value = 3;
        numGhe.Value = 8;
        numHang.Enabled = numGhe.Enabled = true;
        btnLuu.Text = "Tạo phòng";
    }

    // Tìm theo từ khóa đang nhập.
    private async void btnTim_Click(object? sender, EventArgs e)
    {
        tuKhoa = txtTuKhoa.Text;
        await ThucHienAsync(async () =>
        {
            await TaiDuLieuAsync();
            ThongBao($"Tìm thấy {dgvPhong.RowCount} phòng.");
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

    // Bỏ việc đang sửa, nhập phòng mới.
    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        NhapMoi();
        txtTenPhong.Focus();
    }

    // Đưa phòng đang chọn lên ô nhập để đổi tên.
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

    // Đang sửa thì đổi tên phòng, ngược lại thì tạo phòng mới.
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

    // Hỏi xác nhận rồi xóa phòng cùng toàn bộ ghế.
    private async void btnXoa_Click(object? sender, EventArgs e)
    {
        if (PhongChon is not Phong phong) return;
        int soGhe = phong.SoHang * phong.SoGheMoiHang;
        if (!XacNhan($"Xóa phòng “{phong.TenPhong}” cùng {soGhe} ghế?")) return;
        await GhiRoiTaiLaiAsync(() => dichVu.XoaPhongAsync(phong.Id), "Đã xóa phòng và ghế.");
    }

    // Tải danh sách ghế và mở cửa sổ sơ đồ.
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
