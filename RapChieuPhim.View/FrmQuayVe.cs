using Microsoft.Data.SqlClient;
using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

// Quầy vé của một suất chiếu: đặt ghế, bán vé, hủy đặt, tìm vé.
internal sealed class FrmQuayVe : Form
{
    // Các điều khiển trên form. Form này dựng giao diện bằng code thay cho Designer.
    private readonly IRapService dichVu;
    private readonly DongLichChieu suat;
    private readonly DataGridView bang = new();
    private readonly TextBox ten = new() { Width = 165, MaxLength = 100 };
    private readonly NumericUpDown gia = new()
    {
        Minimum = 1, Maximum = 10000000, Value = 70000, Increment = 5000,
        ThousandsSeparator = true, Width = 110
    };
    private readonly Button dat = new() { Text = "Đặt ghế", AutoSize = true };
    private readonly Button ban = new() { Text = "Bán vé", AutoSize = true };
    private readonly Button huy = new() { Text = "Hủy đặt", AutoSize = true };
    private readonly Button tai = new() { Text = "Tải lại ghế", AutoSize = true };
    private readonly Label thongBao = new() { Dock = DockStyle.Bottom, Height = 35, TextAlign = ContentAlignment.MiddleLeft };
    private readonly TextBox tim = new() { Width = 165, MaxLength = 100, PlaceholderText = "Tên khách, ghế, trạng thái" };
    // Toàn bộ ghế đã tải của suất, dùng để lọc khi tìm vé.
    private List<DongGhe> tatCaGhe = new();
    private bool dangXuLy;
    // Ghế ở dòng đang chọn trong bảng.
    private DongGhe? GheChon => bang.CurrentRow?.DataBoundItem as DongGhe;

    // Dựng giao diện và gắn sự kiện cho các nút.
    public FrmQuayVe(IRapService dichVu, DongLichChieu suat)
    {
        this.dichVu = dichVu;
        this.suat = suat;
        Text = $"Quầy vé · {suat.TenPhim}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(860, 530);
        MinimumSize = new Size(740, 400);
        Padding = new Padding(12);
        Font = new Font("Segoe UI", 10F);
        var tieuDe = new Label { Dock = DockStyle.Top, Height = 42, TextAlign = ContentAlignment.MiddleLeft,
            Text = $"{suat.TenPhim}   •   {suat.TenPhong}   •   {suat.BatDau:dd/MM/yyyy HH:mm}" };
        var nhap = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
        nhap.Controls.Add(new Label { Text = "Tên khách", AutoSize = true, Padding = new Padding(0, 5, 0, 0) });
        nhap.Controls.Add(ten);
        nhap.Controls.Add(new Label { Text = "Giá vé (đồng)", AutoSize = true, Padding = new Padding(12, 5, 0, 0) });
        nhap.Controls.Add(gia);
        var nut = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44 };
        nut.Controls.AddRange(new Control[] { dat, ban, huy, tai });
        nut.Controls.Add(new Label { Text = "Tìm vé", AutoSize = true, Padding = new Padding(12, 5, 0, 0) });
        nut.Controls.Add(tim);
        bang.Dock = DockStyle.Fill;
        bang.AutoGenerateColumns = false;
        bang.ReadOnly = true;
        bang.AllowUserToAddRows = false;
        bang.AllowUserToDeleteRows = false;
        bang.MultiSelect = false;
        bang.RowHeadersVisible = false;
        bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ThemCot("KyHieu", "Ghế");
        ThemCot("TrangThai", "Trạng thái");
        ThemCot("TenKhach", "Khách đặt");
        ThemCot("GiaVe", "Giá vé (đồng)", "N0");
        Controls.AddRange(new Control[] { bang, nut, nhap, tieuDe, thongBao });
        // Gắn sự kiện: mỗi nút gọi CapNhatAsync với thao tác tương ứng.
        Shown += async (_, _) => await CapNhatAsync(null);
        tai.Click += async (_, _) => await CapNhatAsync(null);
        dat.Click += async (_, _) => await CapNhatAsync(ThaoTacVe.Dat);
        ban.Click += async (_, _) => await CapNhatAsync(ThaoTacVe.Ban);
        huy.Click += async (_, _) => await CapNhatAsync(ThaoTacVe.HuyDat);
        tim.TextChanged += (_, _) => HienDanhSach(GheChon?.GheId);
        // SelectionChanged có thể chạy khi CurrentRow còn là dòng cũ, nên dùng CurrentCellChanged.
        bang.CurrentCellChanged += (_, _) => HienThiGhe();
        HienThiGhe();
    }

    // Thêm một cột vào bảng ghế, thuocTinh là tên thuộc tính của DongGhe.
    private void ThemCot(string thuocTinh, string nhan, string dinhDang = "")
    {
        var cot = new DataGridViewTextBoxColumn { DataPropertyName = thuocTinh, HeaderText = nhan };
        cot.DefaultCellStyle.Format = dinhDang;
        bang.Columns.Add(cot);
    }

    // Lọc trên danh sách đã tải, nên gõ tới đâu lọc tới đó mà không truy vấn lại CSDL.
    private void HienDanhSach(int? gheId)
    {
        string tuKhoa = XuLyChuoi.CatKhoangTrang(tim.Text);
        var ketQua = new List<DongGhe>();
        foreach (var ghe in tatCaGhe)
        {
            // Ký hiệu ghế phải khớp hoàn toàn, để tìm A1 không ra cả A10.
            if (XuLyChuoi.BangNhau(ghe.KyHieu, tuKhoa)
                || XuLyChuoi.ChuaTuKhoa(ghe.TenKhach, tuKhoa)
                || XuLyChuoi.ChuaTuKhoa(ghe.TrangThai, tuKhoa))
                ketQua.Add(ghe);
        }
        bang.DataSource = ketQua;
        // Chọn lại ghế đang thao tác trước khi lọc.
        foreach (DataGridViewRow dong in bang.Rows)
            if (dong.DataBoundItem is DongGhe item && item.GheId == gheId)
                bang.CurrentCell = dong.Cells[0];
        HienThiGhe();
    }

    // Đếm số ghế trống, đã đặt, đã bán để hiện dưới bảng.
    private static string DemGhe(List<DongGhe> dsGhe)
    {
        int trong = 0, daDat = 0, daBan = 0;
        foreach (var ghe in dsGhe)
        {
            if (ghe.DaBan) daBan++;
            else if (ghe.VeId != null) daDat++;
            else trong++;
        }
        return $"{dsGhe.Count} ghế: {trong} trống, {daDat} đã đặt, {daBan} đã bán.";
    }

    // Hiện thông tin ghế đang chọn và chỉ bật những nút hợp lệ với trạng thái của ghế.
    private void HienThiGhe()
    {
        var ghe = GheChon;
        bool trong = ghe != null && ghe.VeId == null;
        bool daDat = ghe?.VeId != null && !ghe.DaBan;
        ten.Text = ghe?.TenKhach ?? "";
        gia.Value = ghe?.GiaVe ?? 70000;
        ten.Enabled = gia.Enabled = trong && !dangXuLy;
        dat.Enabled = trong && !dangXuLy;
        ban.Enabled = (trong || daDat) && !dangXuLy;
        huy.Enabled = daDat && !dangXuLy;
    }

    // Thực hiện thao tác rồi tải lại danh sách ghế. thaoTac = null là chỉ tải lại.
    private async Task CapNhatAsync(ThaoTacVe? thaoTac)
    {
        if (dangXuLy) return;
        var ghe = GheChon;
        string khach = ten.Text;
        int giaChon = (int)gia.Value;
        if (thaoTac.HasValue && ghe == null) return;
        // Bán và hủy đặt cần hỏi lại trước khi ghi.
        if (thaoTac == ThaoTacVe.Ban || thaoTac == ThaoTacVe.HuyDat)
        {
            string hoi = thaoTac == ThaoTacVe.Ban
                ? $"Xác nhận thu {giaChon:N0} đồng cho ghế {ghe!.KyHieu}?"
                : $"Hủy đặt ghế {ghe!.KyHieu} của {ghe.TenKhach}?";
            if (MessageBox.Show(this, hoi, "Quầy vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
        }
        // Khóa các điều khiển trong lúc chờ CSDL.
        dangXuLy = true;
        tai.Enabled = bang.Enabled = dat.Enabled = ban.Enabled = huy.Enabled = ten.Enabled = gia.Enabled = tim.Enabled = false;
        string ketQua = "";
        try
        {
            if (thaoTac.HasValue)
            {
                await dichVu.GhiNhanVeAsync(suat.Id, ghe!.GheId, ghe.VeId, thaoTac.Value, khach, giaChon);
                ketQua = thaoTac.Value switch
                {
                    ThaoTacVe.Dat => $"Đã đặt ghế {ghe.KyHieu}.",
                    ThaoTacVe.Ban => $"Đã thu {giaChon:N0} đồng cho ghế {ghe.KyHieu}.",
                    _ => $"Đã hủy đặt ghế {ghe.KyHieu}."
                };
            }
        }
        catch (Exception ex)
        {
            // Hai quầy tranh cùng một ghế: báo bằng câu dễ hiểu.
            ketQua = ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 }
                ? "Ghế vừa được quầy khác xử lý. Kiểm tra lại trạng thái." : ex.Message;
        }
        try
        {
            // Luôn tải lại, kể cả khi thao tác lỗi, để thấy trạng thái mới nhất.
            var ds = await dichVu.LayGheTheoSuatAsync(suat.Id);
            if (IsDisposed) return;
            tatCaGhe = ds;
            HienDanhSach(ghe?.GheId);
            thongBao.Text = ketQua.Length > 0 ? ketQua : DemGhe(ds);
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            tatCaGhe = new();
            bang.DataSource = null;
            thongBao.Text = ketQua + " Hãy tải lại ghế.";
            MessageBox.Show(this, ex.GetBaseException().Message, "Tải danh sách ghế");
        }
        finally
        {
            dangXuLy = false;
            if (!IsDisposed)
            {
                tai.Enabled = bang.Enabled = tim.Enabled = true;
                HienThiGhe();
            }
        }
    }

    // Không cho đóng cửa sổ khi đang ghi dữ liệu.
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (dangXuLy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        base.OnFormClosing(e);
    }
}
