using RapChieuPhim.Business;

namespace RapChieuPhim.View;

public partial class UcDoanhThu : UcQuanLy
{
    private readonly IRapService dichVu = null!;

    // Ô ngày chưa đánh dấu nghĩa là không giới hạn đầu đó.
    private DateTime? TuNgay => dtpTuNgay.Checked ? dtpTuNgay.Value.Date : null;
    private DateTime? DenNgay => dtpDenNgay.Checked ? dtpDenNgay.Value.Date : null;

    // Visual Studio Designer cần constructor không tham số.
    public UcDoanhThu() => InitializeComponent();
    public UcDoanhThu(IRapService dichVu) : this() => this.dichVu = dichVu;

    protected override async Task TaiDuLieuAsync()
    {
        var dong = await dichVu.LayDoanhThuAsync(TuNgay, DenNgay);
        dgvDoanhThu.DataSource = dong;
        lblTong.Text = $"Tổng: {dong.Sum(d => d.SoVe):N0} vé   ·   {dong.Sum(d => d.DoanhThu):N0} đồng";
    }

    private async void btnXem_Click(object? sender, EventArgs e) => await TaiLaiAsync();

    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        dtpTuNgay.Checked = dtpDenNgay.Checked = false;
        await TaiLaiAsync();
    }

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
