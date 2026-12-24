namespace RapChieuPhim.View;

// Khai báo và đặt thuộc tính cho các điều khiển. Xử lý sự kiện nằm ở tệp .cs cùng tên.
partial class UcPhim
{
    private Label lblTuKhoa = null!;
    private TextBox txtTuKhoa = null!;
    private Button btnTim = null!;
    private Button btnBoLoc = null!;
    private FlowLayoutPanel pnlTim = null!;
    private Label lblTenPhim = null!;
    private TextBox txtTenPhim = null!;
    private Label lblPhut = null!;
    private NumericUpDown numPhut = null!;
    private FlowLayoutPanel pnlNhap = null!;
    private Button btnLuu = null!;
    private Button btnSua = null!;
    private Button btnNhapMoi = null!;
    private Button btnXoa = null!;
    private FlowLayoutPanel pnlNut = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colTenPhim = null!;
    private DataGridViewTextBoxColumn colThoiLuongPhut = null!;
    private DataGridView dgvPhim = null!;

    private void InitializeComponent()
    {
        lblTuKhoa = new Label();
        txtTuKhoa = new TextBox();
        btnTim = new Button();
        btnBoLoc = new Button();
        pnlTim = new FlowLayoutPanel();
        lblTenPhim = new Label();
        txtTenPhim = new TextBox();
        lblPhut = new Label();
        numPhut = new NumericUpDown();
        pnlNhap = new FlowLayoutPanel();
        btnLuu = new Button();
        btnSua = new Button();
        btnNhapMoi = new Button();
        btnXoa = new Button();
        pnlNut = new FlowLayoutPanel();
        colId = new DataGridViewTextBoxColumn();
        colTenPhim = new DataGridViewTextBoxColumn();
        colThoiLuongPhut = new DataGridViewTextBoxColumn();
        dgvPhim = new DataGridView();
        SuspendLayout();
        // lblTuKhoa
        lblTuKhoa.AutoSize = true;
        lblTuKhoa.Margin = new Padding(3, 9, 3, 0);
        lblTuKhoa.Text = "Tìm theo tên";
        lblTuKhoa.Name = "lblTuKhoa";
        // txtTuKhoa
        txtTuKhoa.Margin = new Padding(3, 5, 12, 3);
        txtTuKhoa.MaxLength = 150;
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
        // lblTenPhim
        lblTenPhim.AutoSize = true;
        lblTenPhim.Margin = new Padding(3, 9, 3, 0);
        lblTenPhim.Text = "Tên phim";
        lblTenPhim.Name = "lblTenPhim";
        // txtTenPhim
        txtTenPhim.Margin = new Padding(3, 5, 12, 3);
        txtTenPhim.MaxLength = 150;
        txtTenPhim.Width = 330;
        txtTenPhim.Name = "txtTenPhim";
        // lblPhut
        lblPhut.AutoSize = true;
        lblPhut.Margin = new Padding(3, 9, 3, 0);
        lblPhut.Text = "Thời lượng (phút)";
        lblPhut.Name = "lblPhut";
        // numPhut
        numPhut.Margin = new Padding(3, 5, 12, 3);
        numPhut.Minimum = 1;
        numPhut.Maximum = 1440;
        numPhut.Value = 90;
        numPhut.Width = 90;
        numPhut.Name = "numPhut";
        // pnlNhap
        pnlNhap.Controls.Add(lblTenPhim);
        pnlNhap.Controls.Add(txtTenPhim);
        pnlNhap.Controls.Add(lblPhut);
        pnlNhap.Controls.Add(numPhut);
        pnlNhap.AutoSize = true;
        pnlNhap.Dock = DockStyle.Top;
        pnlNhap.Padding = new Padding(0, 2, 0, 4);
        pnlNhap.Name = "pnlNhap";
        // btnLuu
        btnLuu.AutoSize = true;
        btnLuu.Margin = new Padding(3, 3, 6, 3);
        btnLuu.MinimumSize = new Size(100, 34);
        btnLuu.Text = "Thêm phim";
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.BackColor = Color.FromArgb(36, 75, 109);
        btnLuu.ForeColor = Color.White;
        btnLuu.Name = "btnLuu";
        btnLuu.Click += btnLuu_Click;
        // btnSua
        btnSua.AutoSize = true;
        btnSua.Margin = new Padding(3, 3, 6, 3);
        btnSua.MinimumSize = new Size(100, 34);
        btnSua.Text = "Sửa dòng chọn";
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
        // pnlNut
        pnlNut.Controls.Add(btnLuu);
        pnlNut.Controls.Add(btnSua);
        pnlNut.Controls.Add(btnNhapMoi);
        pnlNut.Controls.Add(btnXoa);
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
        // colTenPhim
        colTenPhim.DataPropertyName = "TenPhim";
        colTenPhim.HeaderText = "Tên phim";
        colTenPhim.FillWeight = 62F;
        colTenPhim.ReadOnly = true;
        colTenPhim.Name = "colTenPhim";
        // colThoiLuongPhut
        colThoiLuongPhut.DataPropertyName = "ThoiLuongPhut";
        colThoiLuongPhut.HeaderText = "Thời lượng (phút)";
        colThoiLuongPhut.FillWeight = 24F;
        colThoiLuongPhut.ReadOnly = true;
        colThoiLuongPhut.Name = "colThoiLuongPhut";
        // dgvPhim
        dgvPhim.Columns.Add(colId);
        dgvPhim.Columns.Add(colTenPhim);
        dgvPhim.Columns.Add(colThoiLuongPhut);
        dgvPhim.AllowUserToAddRows = false;
        dgvPhim.AllowUserToDeleteRows = false;
        dgvPhim.AutoGenerateColumns = false;
        dgvPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhim.BackgroundColor = Color.White;
        dgvPhim.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPhim.Dock = DockStyle.Fill;
        dgvPhim.MultiSelect = false;
        dgvPhim.ReadOnly = true;
        dgvPhim.RowHeadersVisible = false;
        dgvPhim.RowTemplate.Height = 30;
        dgvPhim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhim.Name = "dgvPhim";
        // UcPhim
        AutoScaleMode = AutoScaleMode.Inherit;
        BackColor = Color.White;
        Controls.Add(dgvPhim);
        Controls.Add(pnlNut);
        Controls.Add(pnlNhap);
        Controls.Add(pnlTim);
        Name = "UcPhim";
        Padding = new Padding(12);
        Size = new Size(940, 480);
        ResumeLayout(false);
        PerformLayout();
    }
}
