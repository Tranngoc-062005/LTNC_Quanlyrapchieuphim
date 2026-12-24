using System.Drawing.Drawing2D;
using RapChieuPhim.Entities;

namespace RapChieuPhim.View;

// Cửa sổ sơ đồ ghế của một phòng, chỉ để xem.
internal sealed class FrmSoDoGhe : Form
{
    public FrmSoDoGhe(Phong phong, IReadOnlyList<Ghe> danhSachGhe)
    {
        Text = $"Sơ đồ ghế · {phong.TenPhong}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(760, 460);
        MinimumSize = new Size(500, 320);
        Font = new Font("Segoe UI", 10F);
        var tieuDe = new Label
        {
            Dock = DockStyle.Top, Height = 52, TextAlign = ContentAlignment.MiddleCenter,
            Text = $"{phong.TenPhong}   ·   {danhSachGhe.Count} ghế   ·   Phía màn chiếu",
            ForeColor = Color.White, BackColor = Color.FromArgb(38, 62, 90)
        };
        Controls.Add(new BangGhe(phong, danhSachGhe));
        Controls.Add(tieuDe);
    }

    // Vùng vẽ ghế. Tự vẽ bằng Graphics, vì tạo hàng nghìn nút sẽ chậm.
    private sealed class BangGhe : Panel
    {
        // Khoảng cách giữa hai ghế theo chiều ngang, chiều dọc và lề, tính bằng pixel.
        private const int BuocNgang = 58, BuocDoc = 43, Le = 16;
        private readonly IReadOnlyList<Ghe> danhSachGhe;

        public BangGhe(Phong phong, IReadOnlyList<Ghe> danhSachGhe)
        {
            this.danhSachGhe = danhSachGhe;
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            DoubleBuffered = true;
            // Phòng lớn hơn cửa sổ thì hiện thanh cuộn.
            AutoScroll = true;
            AutoScrollMinSize = new Size(2 * Le + phong.SoGheMoiHang * BuocNgang, 2 * Le + phong.SoHang * BuocDoc);
        }

        // Windows gọi hàm này mỗi khi cần vẽ lại vùng ghế.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var nen = new SolidBrush(Color.FromArgb(226, 238, 246));
            using var chu = new SolidBrush(Color.FromArgb(30, 52, 69));
            using var canGiua = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            // Dịch hình theo vị trí thanh cuộn.
            e.Graphics.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (var ghe in danhSachGhe)
            {
                // Ký hiệu C12: chữ C là hàng thứ 2 (tính từ 0), phần số là vị trí 12.
                int hang = ghe.KyHieu[0] - 'A';
                int cot = 0;
                for (int i = 1; i < ghe.KyHieu.Length; i++)
                    cot = cot * 10 + (ghe.KyHieu[i] - '0');
                var o = new Rectangle(Le + (cot - 1) * BuocNgang, Le + hang * BuocDoc, 50, 34);
                e.Graphics.FillRectangle(nen, o);
                e.Graphics.DrawString(ghe.KyHieu, Font, chu, o, canGiua);
            }
        }
    }
}
