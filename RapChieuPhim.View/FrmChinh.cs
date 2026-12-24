using RapChieuPhim.Business;

namespace RapChieuPhim.View;

// Khung chính: kết nối CSDL và chứa bốn màn hình. Nghiệp vụ nằm trong từng UserControl.
public partial class FrmChinh : Form
{
    private readonly IRapService dichVu = null!;
    // true khi đã kết nối được CSDL.
    private bool sanSang;

    // Visual Studio Designer cần constructor không tham số.
    public FrmChinh() => InitializeComponent();

    // Constructor mà DI container gọi, nhận sẵn bốn màn hình.
    public FrmChinh(IRapService dichVu, UcPhim ucPhim, UcPhong ucPhong,
        UcLichChieu ucLichChieu, UcDoanhThu ucDoanhThu) : this()
    {
        this.dichVu = dichVu;
        GanManHinh(tabPhim, ucPhim);
        GanManHinh(tabPhong, ucPhong);
        GanManHinh(tabLich, ucLichChieu);
        GanManHinh(tabDoanhThu, ucDoanhThu);
    }

    // Tìm màn hình nằm trong tab đang mở.
    private UcQuanLy? ManHinhDangMo
    {
        get
        {
            if (tabQuanLy.SelectedTab == null) return null;
            foreach (Control dieuKhien in tabQuanLy.SelectedTab.Controls)
                if (dieuKhien is UcQuanLy manHinh) return manHinh;
            return null;
        }
    }

    // Đặt một màn hình vào tab và nhận thông báo từ màn hình đó.
    private void GanManHinh(TabPage tab, UcQuanLy manHinh)
    {
        manHinh.Dock = DockStyle.Fill;
        manHinh.CoThongBao += (_, noiDung) => lblTrangThai.Text = noiDung;
        tab.Controls.Add(manHinh);
    }

    // Khi form vừa hiện ra: kết nối CSDL và nạp tab đầu tiên.
    private async void FrmChinh_Shown(object? sender, EventArgs e) => await TaiManHinhAsync();
    private async void btnTaiLai_Click(object? sender, EventArgs e) => await TaiManHinhAsync();

    // Nạp lại khi chuyển tab để thấy dữ liệu vừa sửa ở tab khác.
    private async void tabQuanLy_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (sanSang) await TaiManHinhAsync();
    }

    // Lần đầu thì chuẩn bị CSDL, sau đó nạp dữ liệu cho màn hình đang mở.
    private async Task TaiManHinhAsync()
    {
        btnTaiLai.Enabled = false;
        try
        {
            if (!sanSang)
            {
                await dichVu.KhoiTaoAsync();
                sanSang = true;
                if (IsDisposed) return;
                tabQuanLy.Enabled = true;
            }
            if (ManHinhDangMo is UcQuanLy manHinh)
                await manHinh.TaiLaiAsync();
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            lblTrangThai.Text = "Chưa kết nối được cơ sở dữ liệu.";
            MessageBox.Show(this,
                "Chưa kết nối được cơ sở dữ liệu. Kiểm tra SQL Server/LocalDB và mục RapDb trong App.config, rồi bấm Tải lại."
                + Environment.NewLine + Environment.NewLine + ex.GetBaseException().Message,
                "Quản lý rạp chiếu phim", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        finally
        {
            if (!IsDisposed) btnTaiLai.Enabled = true;
        }
    }
}
