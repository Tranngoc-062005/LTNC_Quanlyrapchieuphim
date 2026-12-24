namespace RapChieuPhim.View;

// Khai báo và đặt thuộc tính cho các điều khiển. Xử lý sự kiện nằm ở tệp .cs cùng tên.
partial class FrmChinh
{
    private Panel pnlTieuDe = null!;
    private Label lblTieuDe = null!;
    private Button btnTaiLai = null!;
    private Label lblTrangThai = null!;
    private TabControl tabQuanLy = null!;
    private TabPage tabPhim = null!;
    private TabPage tabPhong = null!;
    private TabPage tabLich = null!;
    private TabPage tabDoanhThu = null!;

    private void InitializeComponent()
    {
        pnlTieuDe = new Panel();
        lblTieuDe = new Label();
        btnTaiLai = new Button();
        lblTrangThai = new Label();
        tabQuanLy = new TabControl();
        tabPhim = new TabPage();
        tabPhong = new TabPage();
        tabLich = new TabPage();
        tabDoanhThu = new TabPage();
        SuspendLayout();
        // pnlTieuDe
        pnlTieuDe.BackColor = Color.FromArgb(233, 241, 247);
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Controls.Add(btnTaiLai);
        pnlTieuDe.Dock = DockStyle.Top;
        pnlTieuDe.Height = 66;
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Padding = new Padding(18, 12, 18, 12);
        // lblTieuDe
        lblTieuDe.Dock = DockStyle.Fill;
        lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(34, 62, 88);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Text = "Quản lý rạp chiếu phim";
        lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
        // btnTaiLai
        btnTaiLai.Dock = DockStyle.Right;
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Size = new Size(100, 34);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.UseVisualStyleBackColor = true;
        btnTaiLai.Click += btnTaiLai_Click;
        // lblTrangThai
        lblTrangThai.Dock = DockStyle.Bottom;
        lblTrangThai.Height = 32;
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Padding = new Padding(14, 0, 0, 0);
        lblTrangThai.Text = "Đang kết nối cơ sở dữ liệu…";
        lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        // tabQuanLy
        tabQuanLy.Controls.Add(tabPhim);
        tabQuanLy.Controls.Add(tabPhong);
        tabQuanLy.Controls.Add(tabLich);
        tabQuanLy.Controls.Add(tabDoanhThu);
        tabQuanLy.Dock = DockStyle.Fill;
        tabQuanLy.Enabled = false;
        tabQuanLy.Name = "tabQuanLy";
        tabQuanLy.SelectedIndexChanged += tabQuanLy_SelectedIndexChanged;
        // tabPhim
        tabPhim.BackColor = Color.White;
        tabPhim.Name = "tabPhim";
        tabPhim.Text = "Phim";
        // tabPhong
        tabPhong.BackColor = Color.White;
        tabPhong.Name = "tabPhong";
        tabPhong.Text = "Phòng và ghế";
        // tabLich
        tabLich.BackColor = Color.White;
        tabLich.Name = "tabLich";
        tabLich.Text = "Lịch chiếu";
        // tabDoanhThu
        tabDoanhThu.BackColor = Color.White;
        tabDoanhThu.Name = "tabDoanhThu";
        tabDoanhThu.Text = "Doanh thu theo phim";
        // FrmChinh
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 620);
        Controls.Add(tabQuanLy);
        Controls.Add(pnlTieuDe);
        Controls.Add(lblTrangThai);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(920, 500);
        Name = "FrmChinh";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý rạp chiếu phim";
        Shown += FrmChinh_Shown;
        ResumeLayout(false);
    }
}
