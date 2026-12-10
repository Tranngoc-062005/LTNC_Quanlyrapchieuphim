using System.Drawing.Drawing2D;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.View;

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

    private sealed class BangGhe : Panel
    {
        private const int BuocNgang = 58, BuocDoc = 43, Le = 16;
        private readonly Phong phong;
        private readonly HashSet<string> kyHieu = new();

        public BangGhe(Phong phong, IReadOnlyList<Ghe> danhSachGhe)
        {
            this.phong = phong;
            foreach (var ghe in danhSachGhe) kyHieu.Add(ghe.KyHieu);
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            DoubleBuffered = true;
            AutoScroll = true;
            AutoScrollMinSize = new Size(2 * Le + phong.SoGheMoiHang * BuocNgang, 2 * Le + phong.SoHang * BuocDoc);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var nen = new SolidBrush(Color.FromArgb(226, 238, 246));
            using var chu = new SolidBrush(Color.FromArgb(30, 52, 69));
            using var canGiua = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            for (int hang = 0; hang < phong.SoHang; hang++)
            {
                for (int cot = 1; cot <= phong.SoGheMoiHang; cot++)
                {
                    string ten = $"{(char)('A' + hang)}{cot}";
                    if (!kyHieu.Contains(ten)) continue;
                    var o = new Rectangle(Le + (cot - 1) * BuocNgang, Le + hang * BuocDoc, 50, 34);
                    e.Graphics.FillRectangle(nen, o);
                    e.Graphics.DrawString(ten, Font, chu, o, canGiua);
                }
            }
        }
    }
}
