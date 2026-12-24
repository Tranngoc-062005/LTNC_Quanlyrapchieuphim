namespace RapChieuPhim.View;

// Khai báo và đặt thuộc tính cho các điều khiển. Xử lý sự kiện nằm ở tệp .cs cùng tên.
partial class UcLichChieu
{
    private Label lblLocNgay = null!;
    private DateTimePicker dtpLocNgay = null!;
    private Label lblTuKhoa = null!;
    private TextBox txtTuKhoa = null!;
    private Button btnTim = null!;
    private Button btnBoLoc = null!;
    private FlowLayoutPanel pnlTim = null!;
    private Label lblPhim = null!;
    private ComboBox cboPhim = null!;
    private Label lblPhong = null!;
    private ComboBox cboPhong = null!;
    private Label lblBatDau = null!;
    private DateTimePicker dtpBatDau = null!;
    private FlowLayoutPanel pnlNhap = null!;
    private Button btnLuu = null!;
    private Button btnSua = null!;
    private Button btnNhapMoi = null!;
    private Button btnXoa = null!;
    private Button btnQuayVe = null!;
    private FlowLayoutPanel pnlNut = null!;
    private DataGridViewTextBoxColumn colId = null!;
    private DataGridViewTextBoxColumn colTenPhim = null!;
    private DataGridViewTextBoxColumn colTenPhong = null!;
    private DataGridViewTextBoxColumn colBatDau = null!;
    private DataGridViewTextBoxColumn colKetThuc = null!;
    private DataGridView dgvLich = null!;

    private void InitializeComponent()
    {
        lblLocNgay = new Label();
        dtpLocNgay = new DateTimePicker();
        lblTuKhoa = new Label();
        txtTuKhoa = new TextBox();
        btnTim = new Button();
        btnBoLoc = new Button();
        pnlTim = new FlowLayoutPanel();
        lblPhim = new Label();
        cboPhim = new ComboBox();
        lblPhong = new Label();
        cboPhong = new ComboBox();
        lblBatDau = new Label();
        dtpBatDau = new DateTimePicker();
        pnlNhap = new FlowLayoutPanel();
        btnLuu = new Button();
        btnSua = new Button();
        btnNhapMoi = new Button();
        btnXoa = new Button();
        btnQuayVe = new Button();
        pnlNut = new FlowLayoutPanel();
        colId = new DataGridViewTextBoxColumn();
        colTenPhim = new DataGridViewTextBoxColumn();
        colTenPhong = new DataGridViewTextBoxColumn();
        colBatDau = new DataGridViewTextBoxColumn();
        colKetThuc = new DataGridViewTextBoxColumn();
        dgvLich = new DataGridView();
        SuspendLayout();
        // lblLocNgay
        lblLocNgay.AutoSize = true;
        lblLocNgay.Margin = new Padding(3, 9, 3, 0);
        lblLocNgay.Text = "Ngày chiếu";
        lblLocNgay.Name = "lblLocNgay";
        // dtpLocNgay
        dtpLocNgay.CustomFormat = "dd/MM/yyyy";
        dtpLocNgay.Format = DateTimePickerFormat.Custom;
        dtpLocNgay.Margin = new Padding(3, 5, 12, 3);
        dtpLocNgay.Width = 150;
        dtpLocNgay.ShowCheckBox = true;
        dtpLocNgay.Checked = false;
        dtpLocNgay.Name = "dtpLocNgay";
        // lblTuKhoa
        lblTuKhoa.AutoSize = true;
        lblTuKhoa.Margin = new Padding(3, 9, 3, 0);
        lblTuKhoa.Text = "Tên phim";
        lblTuKhoa.Name = "lblTuKhoa";
        // txtTuKhoa
        txtTuKhoa.Margin = new Padding(3, 5, 12, 3);
        txtTuKhoa.MaxLength = 150;
        txtTuKhoa.Width = 220;
        txtTuKhoa.Name = "txtTuKhoa";
        txtTuKhoa.KeyDown += txtTuKhoa_KeyDown;
        // btnTim
        btnTim.AutoSize = true;
        btnTim.Margin = new Padding(3, 3, 6, 3);
        btnTim.MinimumSize = new Size(100, 34);
        btnTim.Text = "Lọc";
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
        pnlTim.Controls.Add(lblLocNgay);
        pnlTim.Controls.Add(dtpLocNgay);
        pnlTim.Controls.Add(lblTuKhoa);
        pnlTim.Controls.Add(txtTuKhoa);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnBoLoc);
        pnlTim.AutoSize = true;
        pnlTim.Dock = DockStyle.Top;
        pnlTim.Padding = new Padding(0, 2, 0, 4);
        pnlTim.Name = "pnlTim";
        // lblPhim
        lblPhim.AutoSize = true;
        lblPhim.Margin = new Padding(3, 9, 3, 0);
        lblPhim.Text = "Phim";
        lblPhim.Name = "lblPhim";
        // cboPhim
        cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhim.Margin = new Padding(3, 5, 12, 3);
        cboPhim.ValueMember = "Id";
        cboPhim.Width = 270;
        cboPhim.DisplayMember = "TenPhim";
        cboPhim.Name = "cboPhim";
        // lblPhong
        lblPhong.AutoSize = true;
        lblPhong.Margin = new Padding(3, 9, 3, 0);
        lblPhong.Text = "Phòng";
        lblPhong.Name = "lblPhong";
        // cboPhong
        cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhong.Margin = new Padding(3, 5, 12, 3);
        cboPhong.ValueMember = "Id";
        cboPhong.Width = 150;
        cboPhong.DisplayMember = "TenPhong";
        cboPhong.Name = "cboPhong";
        // lblBatDau
        lblBatDau.AutoSize = true;
        lblBatDau.Margin = new Padding(3, 9, 3, 0);
        lblBatDau.Text = "Bắt đầu";
        lblBatDau.Name = "lblBatDau";
        // dtpBatDau
        dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpBatDau.Format = DateTimePickerFormat.Custom;
        dtpBatDau.Margin = new Padding(3, 5, 12, 3);
        dtpBatDau.Width = 180;
        dtpBatDau.ShowUpDown = true;
        dtpBatDau.Name = "dtpBatDau";
        // pnlNhap
        pnlNhap.Controls.Add(lblPhim);
        pnlNhap.Controls.Add(cboPhim);
        pnlNhap.Controls.Add(lblPhong);
        pnlNhap.Controls.Add(cboPhong);
        pnlNhap.Controls.Add(lblBatDau);
        pnlNhap.Controls.Add(dtpBatDau);
        pnlNhap.AutoSize = true;
        pnlNhap.Dock = DockStyle.Top;
        pnlNhap.Padding = new Padding(0, 2, 0, 4);
        pnlNhap.Name = "pnlNhap";
        // btnLuu
        btnLuu.AutoSize = true;
        btnLuu.Margin = new Padding(3, 3, 6, 3);
        btnLuu.MinimumSize = new Size(100, 34);
        btnLuu.Text = "Thêm suất chiếu";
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
        // btnQuayVe
        btnQuayVe.AutoSize = true;
        btnQuayVe.Margin = new Padding(3, 3, 6, 3);
        btnQuayVe.MinimumSize = new Size(100, 34);
        btnQuayVe.Text = "Quầy vé của suất";
        btnQuayVe.UseVisualStyleBackColor = true;
        btnQuayVe.Name = "btnQuayVe";
        btnQuayVe.Click += btnQuayVe_Click;
        // pnlNut
        pnlNut.Controls.Add(btnLuu);
        pnlNut.Controls.Add(btnSua);
        pnlNut.Controls.Add(btnNhapMoi);
        pnlNut.Controls.Add(btnXoa);
        pnlNut.Controls.Add(btnQuayVe);
        pnlNut.AutoSize = true;
        pnlNut.Dock = DockStyle.Top;
        pnlNut.Padding = new Padding(0, 2, 0, 4);
        pnlNut.Name = "pnlNut";
        // colId
        colId.DataPropertyName = "Id";
        colId.HeaderText = "Mã";
        colId.FillWeight = 8F;
        colId.ReadOnly = true;
        colId.Name = "colId";
        // colTenPhim
        colTenPhim.DataPropertyName = "TenPhim";
        colTenPhim.HeaderText = "Phim";
        colTenPhim.FillWeight = 33F;
        colTenPhim.ReadOnly = true;
        colTenPhim.Name = "colTenPhim";
        // colTenPhong
        colTenPhong.DataPropertyName = "TenPhong";
        colTenPhong.HeaderText = "Phòng";
        colTenPhong.FillWeight = 17F;
        colTenPhong.ReadOnly = true;
        colTenPhong.Name = "colTenPhong";
        // colBatDau
        colBatDau.DataPropertyName = "BatDau";
        colBatDau.HeaderText = "Bắt đầu";
        colBatDau.FillWeight = 21F;
        colBatDau.ReadOnly = true;
        colBatDau.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        colBatDau.Name = "colBatDau";
        // colKetThuc
        colKetThuc.DataPropertyName = "KetThuc";
        colKetThuc.HeaderText = "Kết thúc";
        colKetThuc.FillWeight = 21F;
        colKetThuc.ReadOnly = true;
        colKetThuc.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        colKetThuc.Name = "colKetThuc";
        // dgvLich
        dgvLich.Columns.Add(colId);
        dgvLich.Columns.Add(colTenPhim);
        dgvLich.Columns.Add(colTenPhong);
        dgvLich.Columns.Add(colBatDau);
        dgvLich.Columns.Add(colKetThuc);
        dgvLich.AllowUserToAddRows = false;
        dgvLich.AllowUserToDeleteRows = false;
        dgvLich.AutoGenerateColumns = false;
        dgvLich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLich.BackgroundColor = Color.White;
        dgvLich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLich.Dock = DockStyle.Fill;
        dgvLich.MultiSelect = false;
        dgvLich.ReadOnly = true;
        dgvLich.RowHeadersVisible = false;
        dgvLich.RowTemplate.Height = 30;
        dgvLich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLich.Name = "dgvLich";
        // UcLichChieu
        AutoScaleMode = AutoScaleMode.Inherit;
        BackColor = Color.White;
        Controls.Add(dgvLich);
        Controls.Add(pnlNut);
        Controls.Add(pnlNhap);
        Controls.Add(pnlTim);
        Name = "UcLichChieu";
        Padding = new Padding(12);
        Size = new Size(940, 480);
        ResumeLayout(false);
        PerformLayout();
    }
}
