using RapChieuPhim.Business;

namespace RapChieuPhim.View;

// Màn hình thống kê doanh thu theo phim và xuất Excel.
public partial class UcDoanhThu : UcQuanLy
{
    private readonly IRapService dichVu = null!;

    // Ô ngày chưa đánh dấu nghĩa là không giới hạn đầu đó.
    private DateTime? TuNgay => dtpTuNgay.Checked ? dtpTuNgay.Value.Date : null;
    private DateTime? DenNgay => dtpDenNgay.Checked ? dtpDenNgay.Value.Date : null;

    // Visual Studio Designer cần constructor không tham số.
    public UcDoanhThu() => InitializeComponent();
    // Constructor mà DI container gọi, dichVu là tầng Business.
    public UcDoanhThu(IRapService dichVu) : this() => this.dichVu = dichVu;

    // Lấy doanh thu theo khoảng ngày đang chọn và hiện dòng tổng.
    protected override async Task TaiDuLieuAsync()
    {
        var dong = await dichVu.LayDoanhThuAsync(TuNgay, DenNgay);
        dgvDoanhThu.DataSource = dong;
        var tong = dichVu.TinhTong(dong);
        lblTong.Text = $"Tổng: {tong.SoVe:N0} vé   ·   {tong.Tien:N0} đồng";
    }

    // Tính lại theo khoảng ngày đang chọn.
    private async void btnXem_Click(object? sender, EventArgs e) => await TaiLaiAsync();

    // Bỏ giới hạn ngày và xem toàn bộ doanh thu.
    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        dtpTuNgay.Checked = dtpDenNgay.Checked = false;
        await TaiLaiAsync();
    }

    // Hỏi nơi lưu bằng SaveFileDialog rồi ghi báo cáo ra tệp Excel.
    private async void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        using var hopThoai = new SaveFileDialog
        {
            Title = "Lưu báo cáo doanh thu",
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = $"DoanhThu_{DateTime.Today:yyyyMMdd}.xlsx"
        };
        if (hopThoai.ShowDialog(this) != DialogResult.OK) return;
        string duongDan = hopThoai.FileName;
        await ThucHienAsync(async () =>
        {
            await dichVu.XuatDoanhThuAsync(duongDan, TuNgay, DenNgay);
            ThongBao($"Đã xuất báo cáo ra {duongDan}");
        });
    }
}
