namespace RapChieuPhim.View;

// Khai báo và đặt thuộc tính cho các điều khiển. Xử lý sự kiện nằm ở tệp .cs cùng tên.
partial class UcPhong
{
    private Label lblTuKhoa = null!;
    private TextBox txtTuKhoa = null!;
    private Button btnTim = null!;
    private Button btnBoLoc = null!;
    private FlowLayoutPanel pnlTim = null!;
    private Label lblTenPhong = null!;
    private TextBox txtTenPhong = null!;
    private Label lblHang = null!;
    private NumericUpDown numHang = null!;
    private Label lblGhe = null!;
    private NumericUpDown numGhe = null!;
    private FlowLayoutPanel pnlNhap = null!;
    private Button btnLuu = null!;
    private Button btnSua = null!;
    private Button btnNhapMoi = null!;
    private Button btnXoa = null!;
    private Button btnXemGhe = null!;
    private FlowLayoutPanel pnlNut = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colTenPhong = null!;
    private DataGridViewTextBoxColumn colSoHang = null!;
    private DataGridViewTextBoxColumn colSoGheMoiHang = null!;
    private DataGridView dgvPhong = null!;

    private void InitializeComponent()
    {
        lblTuKhoa = new Label();
        txtTuKhoa = new TextBox();
        btnTim = new Button();
        btnBoLoc = new Button();
        pnlTim = new FlowLayoutPanel();
        lblTenPhong = new Label();
        txtTenPhong = new TextBox();
        lblHang = new Label();
        numHang = new NumericUpDown();
        lblGhe = new Label();
        numGhe = new NumericUpDown();
        pnlNhap = new FlowLayoutPanel();
        btnLuu = new Button();
        btnSua = new Button();
        btnNhapMoi = new Button();
        btnXoa = new Button();
        btnXemGhe = new Button();
        pnlNut = new FlowLayoutPanel();
        colId = new DataGridViewTextBoxColumn();
        colTenPhong = new DataGridViewTextBoxColumn();
        colSoHang = new DataGridViewTextBoxColumn();
        colSoGheMoiHang = new DataGridViewTextBoxColumn();
        dgvPhong = new DataGridView();
        SuspendLayout();
        // lblTuKhoa
        lblTuKhoa.AutoSize = true;
        lblTuKhoa.Margin = new Padding(3, 9, 3, 0);
        lblTuKhoa.Text = "Tìm theo tên";
        lblTuKhoa.Name = "lblTuKhoa";
        // txtTuKhoa
        txtTuKhoa.Margin = new Padding(3, 5, 12, 3);
        txtTuKhoa.MaxLength = 60;
        txtTuKhoa.Width = 260;
        txtTuKhoa.Name = "txtTuKhoa";
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
        // btnTim
        btnTim.AutoSize = true;
        btnTim.Margin = new Padding(3, 3, 6, 3);
        btnTim.MinimumSize = new Size(100, 34);
        btnTim.Text = "Tìm";
        btnTim.UseVisualStyleBackColor = true;
        btnTim.Name = "btnTim";
        btnTim.Click += btnTim_Click;
        // btnBoLoc
        btnBoLoc.AutoSize = true;
        btnBoLoc.Margin = new Padding(3, 3, 6, 3);
        btnBoLoc.MinimumSize = new Size(100, 34);
        btnBoLoc.Text = "Bỏ lọc";
        btnBoLoc.UseVisualStyleBackColor = true;
        btnBoLoc.Name = "btnBoLoc";
        btnBoLoc.Click += btnBoLoc_Click;
        // pnlTim
        pnlTim.Controls.Add(lblTuKhoa);
        pnlTim.Controls.Add(txtTuKhoa);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnBoLoc);
        pnlTim.AutoSize = true;
        pnlTim.Dock = DockStyle.Top;
        pnlTim.Padding = new Padding(0, 2, 0, 4);
        pnlTim.Name = "pnlTim";
        // lblTenPhong
        lblTenPhong.AutoSize = true;
        lblTenPhong.Margin = new Padding(3, 9, 3, 0);
        lblTenPhong.Text = "Tên phòng";
        lblTenPhong.Name = "lblTenPhong";
        // txtTenPhong
        txtTenPhong.Margin = new Padding(3, 5, 12, 3);
        txtTenPhong.MaxLength = 60;
        txtTenPhong.Width = 240;
        txtTenPhong.Name = "txtTenPhong";
        // lblHang
        lblHang.AutoSize = true;
        lblHang.Margin = new Padding(3, 9, 3, 0);
        lblHang.Text = "Số hàng (A–Z)";
        lblHang.Name = "lblHang";
        // numHang
        numHang.Margin = new Padding(3, 5, 12, 3);
        numHang.Minimum = 1;
        numHang.Maximum = 26;
        numHang.Value = 3;
        numHang.Width = 70;
        numHang.Name = "numHang";
        // lblGhe
        lblGhe.AutoSize = true;
        lblGhe.Margin = new Padding(3, 9, 3, 0);
        lblGhe.Text = "Số ghế mỗi hàng";
        lblGhe.Name = "lblGhe";
        // numGhe
        numGhe.Margin = new Padding(3, 5, 12, 3);
        numGhe.Minimum = 1;
        numGhe.Maximum = 50;
        numGhe.Value = 8;
        numGhe.Width = 70;
        numGhe.Name = "numGhe";
        // pnlNhap
        pnlNhap.Controls.Add(lblTenPhong);
        pnlNhap.Controls.Add(txtTenPhong);
        pnlNhap.Controls.Add(lblHang);
        pnlNhap.Controls.Add(numHang);
        pnlNhap.Controls.Add(lblGhe);
        pnlNhap.Controls.Add(numGhe);
        pnlNhap.AutoSize = true;
        pnlNhap.Dock = DockStyle.Top;
        pnlNhap.Padding = new Padding(0, 2, 0, 4);
        pnlNhap.Name = "pnlNhap";
        // btnLuu
        btnLuu.AutoSize = true;
        btnLuu.Margin = new Padding(3, 3, 6, 3);
        btnLuu.MinimumSize = new Size(100, 34);
        btnLuu.Text = "Tạo phòng";
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.BackColor = Color.FromArgb(36, 75, 109);
        btnLuu.ForeColor = Color.White;
        btnLuu.Name = "btnLuu";
        btnLuu.Click += btnLuu_Click;
        // btnSua
        btnSua.AutoSize = true;
        btnSua.Margin = new Padding(3, 3, 6, 3);
        btnSua.MinimumSize = new Size(100, 34);
        btnSua.Text = "Đổi tên dòng chọn";
        btnSua.UseVisualStyleBackColor = true;
        btnSua.Name = "btnSua";
        btnSua.Click += btnSua_Click;
        // btnNhapMoi
        btnNhapMoi.AutoSize = true;
        btnNhapMoi.Margin = new Padding(3, 3, 6, 3);
        btnNhapMoi.MinimumSize = new Size(100, 34);
        btnNhapMoi.Text = "Nhập mới";
        btnNhapMoi.UseVisualStyleBackColor = true;
        btnNhapMoi.Name = "btnNhapMoi";
        btnNhapMoi.Click += btnNhapMoi_Click;
        // btnXoa
        btnXoa.AutoSize = true;
        btnXoa.Margin = new Padding(3, 3, 6, 3);
        btnXoa.MinimumSize = new Size(100, 34);
        btnXoa.Text = "Xóa dòng chọn";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Name = "btnXoa";
        btnXoa.Click += btnXoa_Click;
        // btnXemGhe
        btnXemGhe.AutoSize = true;
        btnXemGhe.Margin = new Padding(3, 3, 6, 3);
        btnXemGhe.MinimumSize = new Size(100, 34);
        btnXemGhe.Text = "Xem sơ đồ ghế";
        btnXemGhe.UseVisualStyleBackColor = true;
        btnXemGhe.Name = "btnXemGhe";
        btnXemGhe.Click += btnXemGhe_Click;
        // pnlNut
        pnlNut.Controls.Add(btnLuu);
        pnlNut.Controls.Add(btnSua);
        pnlNut.Controls.Add(btnNhapMoi);
        pnlNut.Controls.Add(btnXoa);
        pnlNut.Controls.Add(btnXemGhe);
        pnlNut.AutoSize = true;
        pnlNut.Dock = DockStyle.Top;
        pnlNut.Padding = new Padding(0, 2, 0, 4);
        pnlNut.Name = "pnlNut";
        // colId
        colId.DataPropertyName = "Id";
        colId.HeaderText = "Mã";
        colId.FillWeight = 14F;
        colId.ReadOnly = true;
        colId.Name = "colId";
        // colTenPhong
        colTenPhong.DataPropertyName = "TenPhong";
        colTenPhong.HeaderText = "Tên phòng";
        colTenPhong.FillWeight = 40F;
        colTenPhong.ReadOnly = true;
        colTenPhong.Name = "colTenPhong";
        // colSoHang
        colSoHang.DataPropertyName = "SoHang";
        colSoHang.HeaderText = "Số hàng";
        colSoHang.FillWeight = 22F;
        colSoHang.ReadOnly = true;
        colSoHang.Name = "colSoHang";
        // colSoGheMoiHang
        colSoGheMoiHang.DataPropertyName = "SoGheMoiHang";
        colSoGheMoiHang.HeaderText = "Ghế mỗi hàng";
        colSoGheMoiHang.FillWeight = 24F;
        colSoGheMoiHang.ReadOnly = true;
        colSoGheMoiHang.Name = "colSoGheMoiHang";
        // dgvPhong
        dgvPhong.Columns.Add(colId);
        dgvPhong.Columns.Add(colTenPhong);
        dgvPhong.Columns.Add(colSoHang);
        dgvPhong.Columns.Add(colSoGheMoiHang);
        dgvPhong.AllowUserToAddRows = false;
        dgvPhong.AllowUserToDeleteRows = false;
        dgvPhong.AutoGenerateColumns = false;
        dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhong.BackgroundColor = Color.White;
        dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPhong.Dock = DockStyle.Fill;
        dgvPhong.MultiSelect = false;
        dgvPhong.ReadOnly = true;
        dgvPhong.RowHeadersVisible = false;
        dgvPhong.RowTemplate.Height = 30;
        dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhong.Name = "dgvPhong";
        // UcPhong
        AutoScaleMode = AutoScaleMode.Inherit;
        BackColor = Color.White;
        Controls.Add(dgvPhong);
        Controls.Add(pnlNut);
        Controls.Add(pnlNhap);
        Controls.Add(pnlTim);
        Name = "UcPhong";
        Padding = new Padding(12);
        Size = new Size(940, 480);
        ResumeLayout(false);
        PerformLayout();
    }
}
