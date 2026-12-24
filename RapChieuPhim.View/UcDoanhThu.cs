using RapChieuPhim.Business;

namespace RapChieuPhim.View;

public partial class UcDoanhThu : UcQuanLy
{
    private readonly IRapService dichVu = null!;

    // Visual Studio Designer cần constructor không tham số.
    public UcDoanhThu() => InitializeComponent();
    public UcDoanhThu(IRapService dichVu) : this() => this.dichVu = dichVu;

    protected override async Task TaiDuLieuAsync()
    {
        // Ô ngày chưa đánh dấu nghĩa là không giới hạn đầu đó.
        DateTime? tuNgay = dtpTuNgay.Checked ? dtpTuNgay.Value : null;
        DateTime? denNgay = dtpDenNgay.Checked ? dtpDenNgay.Value : null;
        var dong = await dichVu.LayDoanhThuAsync(tuNgay, denNgay);
        dgvDoanhThu.DataSource = dong;
        lblTong.Text = $"Tổng: {dong.Sum(d => d.SoVe):N0} vé   ·   {dong.Sum(d => d.DoanhThu):N0} đồng";
    }

    private async void btnXem_Click(object? sender, EventArgs e) => await TaiLaiAsync();

    private async void btnBoLoc_Click(object? sender, EventArgs e)
    {
        dtpTuNgay.Checked = dtpDenNgay.Checked = false;
        await TaiLaiAsync();
    }
}
