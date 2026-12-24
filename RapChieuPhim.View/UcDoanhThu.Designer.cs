namespace RapChieuPhim.View;

// Khai báo và đặt thuộc tính cho các điều khiển. Xử lý sự kiện nằm ở tệp .cs cùng tên.
partial class UcDoanhThu
{
    private Label lblTuNgay = null!;
    private DateTimePicker dtpTuNgay = null!;
    private Label lblDenNgay = null!;
    private DateTimePicker dtpDenNgay = null!;
    private Button btnXem = null!;
    private Button btnBoLoc = null!;
    private Button btnXuatExcel = null!;
    private FlowLayoutPanel pnlLoc = null!;
    private DataGridViewTextBoxColumn colTenPhim = null!;
    private DataGridViewTextBoxColumn colSoVe = null!;
    private DataGridViewTextBoxColumn colDoanhThu = null!;
    private DataGridView dgvDoanhThu = null!;
    private Label lblTong = null!;

    private void InitializeComponent()
    {
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        btnXem = new Button();
        btnBoLoc = new Button();
        btnXuatExcel = new Button();
        pnlLoc = new FlowLayoutPanel();
        colTenPhim = new DataGridViewTextBoxColumn();
        colSoVe = new DataGridViewTextBoxColumn();
        colDoanhThu = new DataGridViewTextBoxColumn();
        dgvDoanhThu = new DataGridView();
        lblTong = new Label();
        SuspendLayout();
        // lblTuNgay
        lblTuNgay.AutoSize = true;
        lblTuNgay.Margin = new Padding(3, 9, 3, 0);
        lblTuNgay.Text = "Thu tiền từ ngày";
        lblTuNgay.Name = "lblTuNgay";
        // dtpTuNgay
        dtpTuNgay.CustomFormat = "dd/MM/yyyy";
        dtpTuNgay.Format = DateTimePickerFormat.Custom;
        dtpTuNgay.Margin = new Padding(3, 5, 12, 3);
        dtpTuNgay.Width = 150;
        dtpTuNgay.ShowCheckBox = true;
        dtpTuNgay.Checked = false;
        dtpTuNgay.Name = "dtpTuNgay";
        // lblDenNgay
        lblDenNgay.AutoSize = true;
        lblDenNgay.Margin = new Padding(3, 9, 3, 0);
        lblDenNgay.Text = "đến ngày";
        lblDenNgay.Name = "lblDenNgay";
        // dtpDenNgay
        dtpDenNgay.CustomFormat = "dd/MM/yyyy";
        dtpDenNgay.Format = DateTimePickerFormat.Custom;
        dtpDenNgay.Margin = new Padding(3, 5, 12, 3);
        dtpDenNgay.Width = 150;
        dtpDenNgay.ShowCheckBox = true;
        dtpDenNgay.Checked = false;
        dtpDenNgay.Name = "dtpDenNgay";
        // btnXem
        btnXem.AutoSize = true;
        btnXem.Margin = new Padding(3, 3, 6, 3);
        btnXem.MinimumSize = new Size(100, 34);
        btnXem.Text = "Xem thống kê";
        btnXem.FlatStyle = FlatStyle.Flat;
        btnXem.BackColor = Color.FromArgb(36, 75, 109);
        btnXem.ForeColor = Color.White;
        btnXem.Name = "btnXem";
        btnXem.Click += btnXem_Click;
        // btnBoLoc
        btnBoLoc.AutoSize = true;
        btnBoLoc.Margin = new Padding(3, 3, 6, 3);
        btnBoLoc.MinimumSize = new Size(100, 34);
        btnBoLoc.Text = "Bỏ lọc";
        btnBoLoc.UseVisualStyleBackColor = true;
        btnBoLoc.Name = "btnBoLoc";
        btnBoLoc.Click += btnBoLoc_Click;
        // btnXuatExcel
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.Margin = new Padding(3, 3, 6, 3);
        btnXuatExcel.MinimumSize = new Size(100, 34);
        btnXuatExcel.Text = "Xuất Excel";
        btnXuatExcel.UseVisualStyleBackColor = true;
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Click += btnXuatExcel_Click;
        // pnlLoc
        pnlLoc.Controls.Add(lblTuNgay);
        pnlLoc.Controls.Add(dtpTuNgay);
        pnlLoc.Controls.Add(lblDenNgay);
        pnlLoc.Controls.Add(dtpDenNgay);
        pnlLoc.Controls.Add(btnXem);
        pnlLoc.Controls.Add(btnBoLoc);
        pnlLoc.Controls.Add(btnXuatExcel);
        pnlLoc.AutoSize = true;
        pnlLoc.Dock = DockStyle.Top;
        pnlLoc.Padding = new Padding(0, 2, 0, 4);
        pnlLoc.Name = "pnlLoc";
        // colTenPhim
        colTenPhim.DataPropertyName = "TenPhim";
        colTenPhim.HeaderText = "Phim";
        colTenPhim.FillWeight = 50F;
        colTenPhim.ReadOnly = true;
        colTenPhim.Name = "colTenPhim";
        // colSoVe
        colSoVe.DataPropertyName = "SoVe";
        colSoVe.HeaderText = "Vé đã bán";
        colSoVe.FillWeight = 20F;
        colSoVe.ReadOnly = true;
        colSoVe.DefaultCellStyle.Format = "N0";
        colSoVe.Name = "colSoVe";
        // colDoanhThu
        colDoanhThu.DataPropertyName = "DoanhThu";
        colDoanhThu.HeaderText = "Doanh thu (đồng)";
        colDoanhThu.FillWeight = 30F;
        colDoanhThu.ReadOnly = true;
        colDoanhThu.DefaultCellStyle.Format = "N0";
        colDoanhThu.Name = "colDoanhThu";
        // dgvDoanhThu
        dgvDoanhThu.Columns.Add(colTenPhim);
        dgvDoanhThu.Columns.Add(colSoVe);
        dgvDoanhThu.Columns.Add(colDoanhThu);
        dgvDoanhThu.AllowUserToAddRows = false;
        dgvDoanhThu.AllowUserToDeleteRows = false;
        dgvDoanhThu.AutoGenerateColumns = false;
        dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDoanhThu.BackgroundColor = Color.White;
        dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDoanhThu.Dock = DockStyle.Fill;
        dgvDoanhThu.MultiSelect = false;
        dgvDoanhThu.ReadOnly = true;
        dgvDoanhThu.RowHeadersVisible = false;
        dgvDoanhThu.RowTemplate.Height = 30;
        dgvDoanhThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDoanhThu.Name = "dgvDoanhThu";
        // lblTong
        lblTong.Dock = DockStyle.Bottom;
        lblTong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTong.Height = 40;
        lblTong.TextAlign = ContentAlignment.MiddleRight;
        lblTong.Name = "lblTong";
        // UcDoanhThu
        AutoScaleMode = AutoScaleMode.Inherit;
        BackColor = Color.White;
        Controls.Add(dgvDoanhThu);
        Controls.Add(pnlLoc);
        Controls.Add(lblTong);
        Name = "UcDoanhThu";
        Padding = new Padding(12);
        Size = new Size(940, 480);
        ResumeLayout(false);
        PerformLayout();
    }
}
