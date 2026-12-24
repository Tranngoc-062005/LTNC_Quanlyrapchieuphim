using Microsoft.Data.SqlClient;
using RapChieuPhim.Business;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

internal sealed class FrmQuayVe : Form
{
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
    private List<DongGhe> tatCaGhe = new();
    private bool dangXuLy;
    private DongGhe? GheChon => bang.CurrentRow?.DataBoundItem as DongGhe;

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

    private void ThemCot(string thuocTinh, string nhan, string dinhDang = "")
    {
        var cot = new DataGridViewTextBoxColumn { DataPropertyName = thuocTinh, HeaderText = nhan };
        cot.DefaultCellStyle.Format = dinhDang;
        bang.Columns.Add(cot);
    }

    // Lọc trên danh sách đã tải, nên gõ tới đâu lọc tới đó mà không truy vấn lại CSDL.
    private void HienDanhSach(int? gheId)
    {
        string tuKhoa = tim.Text.Trim();
        bang.DataSource = tatCaGhe.Where(g => tuKhoa.Length == 0
            || g.KyHieu.Equals(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
            || g.TenKhach.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)
            || g.TrangThai.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)).ToList();
        foreach (DataGridViewRow dong in bang.Rows)
            if (dong.DataBoundItem is DongGhe item && item.GheId == gheId)
                bang.CurrentCell = dong.Cells[0];
        HienThiGhe();
    }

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

    private async Task CapNhatAsync(ThaoTacVe? thaoTac)
    {
        if (dangXuLy) return;
        var ghe = GheChon;
        string khach = ten.Text;
        int giaChon = (int)gia.Value;
        if (thaoTac.HasValue && ghe == null) return;
        if (thaoTac == ThaoTacVe.Ban || thaoTac == ThaoTacVe.HuyDat)
        {
            string hoi = thaoTac == ThaoTacVe.Ban
                ? $"Xác nhận thu {giaChon:N0} đồng cho ghế {ghe!.KyHieu}?"
                : $"Hủy đặt ghế {ghe!.KyHieu} của {ghe.TenKhach}?";
            if (MessageBox.Show(this, hoi, "Quầy vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
        }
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
            ketQua = ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 }
                ? "Ghế vừa được quầy khác xử lý. Kiểm tra lại trạng thái." : ex.Message;
        }
        try
        {
            var ds = await dichVu.LayGheTheoSuatAsync(suat.Id);
            if (IsDisposed) return;
            tatCaGhe = ds;
            HienDanhSach(ghe?.GheId);
            thongBao.Text = ketQua.Length > 0 ? ketQua : $"{ds.Count} ghế: "
                + $"{ds.Count(g => g.VeId == null)} trống, {ds.Count(g => g.VeId != null && !g.DaBan)} đã đặt, "
                + $"{ds.Count(g => g.DaBan)} đã bán.";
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

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (dangXuLy && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
        base.OnFormClosing(e);
    }
}
