using Microsoft.Data.SqlClient;
using RapChieuPhim.Business;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.View;

public partial class FrmChinh : Form
{
    private readonly IRapService? service;
    private IRapService DichVu => service ?? throw new InvalidOperationException("Thiếu dịch vụ quản lý rạp.");
    private Phim? dangSua;
    private bool sanSang;
    private bool dangXuLy;

    public FrmChinh() => InitializeComponent();
    public FrmChinh(IRapService service) : this() => this.service = service;

    private async void FrmChinh_Shown(object? sender, EventArgs e) =>
        await ThucHienAsync(KetNoiAsync);

    private async void btnTaiLai_Click(object? sender, EventArgs e) =>
        await ThucHienAsync(KetNoiAsync);

    private async Task KetNoiAsync()
    {
        if (!sanSang)
            await DichVu.KhoiTaoAsync();
        await TaiDuLieuAsync();
        sanSang = true;
        lblTrangThai.Text = "Đã tải dữ liệu.";
    }

    private async Task TaiDuLieuAsync()
    {
        int? phimCu = (cboPhim.SelectedItem as Phim)?.Id;
        int? phongCu = (cboPhong.SelectedItem as Phong)?.Id;
        var phim = await DichVu.LayPhimAsync();
        var phong = await DichVu.LayPhongAsync();
        var lich = await DichVu.LayLichAsync();

        var doanhThu = await DichVu.LayDoanhThuAsync();
        dgvDoanhThu.DataSource = doanhThu;
        dgvPhim.DataSource = phim;
        dgvPhong.DataSource = phong;
        dgvLich.DataSource = lich;
        // Hai hộp chọn có danh sách riêng để độc lập với dòng đang chọn trong bảng.
        cboPhim.DataSource = new List<Phim>(phim);
        cboPhong.DataSource = new List<Phong>(phong);
        if (phimCu.HasValue && phim.Exists(p => p.Id == phimCu.Value))
            cboPhim.SelectedValue = phimCu.Value;
        if (phongCu.HasValue && phong.Exists(p => p.Id == phongCu.Value))
            cboPhong.SelectedValue = phongCu.Value;
        NhapPhimMoi();
    }

    private async Task ThucHienAsync(Func<Task> congViec)
    {
        if (dangXuLy)
            return;
        dangXuLy = true;
        tabQuanLy.Enabled = false;
        btnTaiLai.Enabled = false;
        UseWaitCursor = true;
        try
        {
            await congViec();
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            string loi = ex.Message;
            if (!sanSang)
                loi = "Chưa kết nối được cơ sở dữ liệu. Kiểm tra SQL Server/LocalDB và mục RapDb trong App.config, rồi bấm Tải lại." +
                      Environment.NewLine + Environment.NewLine + ex.GetBaseException().Message;
            else if (ex.GetBaseException() is SqlException { Number: 1205 })
                loi = "Cửa sổ khác đang cập nhật lịch. Bấm Tải lại rồi kiểm tra suất trước khi thử lại.";
            lblTrangThai.Text = "Thao tác cần kiểm tra.";
            MessageBox.Show(this, loi, "Quản lý rạp chiếu phim", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        finally
        {
            dangXuLy = false;
            if (!IsDisposed)
            {
                tabQuanLy.Enabled = sanSang;
                btnTaiLai.Enabled = true;
                UseWaitCursor = false;
            }
        }
    }

    private async Task SauKhiLuuAsync(string thongBao)
    {
        try
        {
            await TaiDuLieuAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(thongBao + " Bấm Tải lại để cập nhật danh sách.", ex);
        }
        lblTrangThai.Text = thongBao;
    }

    private void NhapPhimMoi()
    {
        dangSua = null;
        txtTenPhim.Clear();
        numPhut.Value = 90;
        btnLuuPhim.Text = "Thêm phim";
    }

    private void btnNhapMoi_Click(object? sender, EventArgs e)
    {
        NhapPhimMoi();
        txtTenPhim.Focus();
    }

    private void btnChonSua_Click(object? sender, EventArgs e)
    {
        if (dgvPhim.CurrentRow?.DataBoundItem is not Phim phim)
            return;
        dangSua = phim;
        txtTenPhim.Text = phim.TenPhim;
        numPhut.Value = phim.ThoiLuongPhut;
        btnLuuPhim.Text = "Lưu thay đổi";
        txtTenPhim.Focus();
    }

    private async void btnLuuPhim_Click(object? sender, EventArgs e) =>
        await ThucHienAsync(async () =>
        {
            await DichVu.LuuPhimAsync(dangSua, txtTenPhim.Text, (int)numPhut.Value);
            await SauKhiLuuAsync("Đã lưu phim.");
        });

    private async void btnXoaPhim_Click(object? sender, EventArgs e)
    {
        if (dgvPhim.CurrentRow?.DataBoundItem is not Phim phim) return;
        if (MessageBox.Show(this, $"Xóa phim “{phim.TenPhim}”?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        await ThucHienAsync(async () =>
        {
            await DichVu.XoaPhimAsync(phim);
            await SauKhiLuuAsync("Đã xóa phim.");
        });
    }

    private async void btnTaoPhong_Click(object? sender, EventArgs e) =>
        await ThucHienAsync(async () =>
        {
            await DichVu.TaoPhongAsync(txtTenPhong.Text, (int)numHang.Value, (int)numGhe.Value);
            txtTenPhong.Clear();
            await SauKhiLuuAsync("Đã tạo phòng và danh sách ghế.");
        });

    private async void btnXemGhe_Click(object? sender, EventArgs e)
    {
        if (dgvPhong.CurrentRow?.DataBoundItem is not Phong phong) return;
        await ThucHienAsync(async () =>
        {
            var ghe = await DichVu.LayGheAsync(phong.Id);
            using var form = new FrmSoDoGhe(phong, ghe);
            UseWaitCursor = false;
            form.ShowDialog(this);
        });
    }

    private async void btnXepLich_Click(object? sender, EventArgs e) =>
        await ThucHienAsync(async () =>
        {
            if (cboPhim.SelectedItem is not Phim phim || cboPhong.SelectedItem is not Phong phong)
                throw new InvalidOperationException("Hãy tạo ít nhất một phim và một phòng trước khi xếp suất.");
            await DichVu.XepSuatAsync(phim.Id, phong.Id, dtpBatDau.Value);
            await SauKhiLuuAsync("Đã thêm suất chiếu.");
        });
    private async void btnQuayVe_Click(object? sender, EventArgs e) =>
        await ThucHienAsync(async () =>
        {
            if (dgvLich.CurrentRow?.DataBoundItem is not RapChieuPhim.DAL.DongLichChieu suat)
                throw new InvalidOperationException("Chọn một suất trong bảng lịch để mở quầy vé.");
            using var quay = new FrmQuayVe(DichVu, suat);
            UseWaitCursor = false;
            quay.ShowDialog(this);
            dgvDoanhThu.DataSource = await DichVu.LayDoanhThuAsync();
        });
}
