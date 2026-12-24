namespace RapChieuPhim.View;

// Lớp cha của các màn hình quản lý: khóa màn hình khi đang chờ và hiển thị lỗi theo cùng một cách.
public class UcQuanLy : UserControl
{
    // true khi một thao tác đang chạy, để bấm hai lần không gây ghi hai lần.
    private bool dangXuLy;

    // Gửi nội dung thông báo lên thanh trạng thái của FrmChinh.
    public event EventHandler<string>? CoThongBao;

    // Mỗi màn hình con override để nạp dữ liệu của riêng mình.
    protected virtual Task TaiDuLieuAsync() => Task.CompletedTask;

    // Nạp lại dữ liệu của màn hình. FrmChinh gọi khi chuyển tab hoặc bấm Tải lại.
    public Task TaiLaiAsync() => ThucHienAsync(async () =>
    {
        await TaiDuLieuAsync();
        ThongBao("Đã tải dữ liệu.");
    });

    protected void ThongBao(string noiDung) => CoThongBao?.Invoke(this, noiDung);

    // Mọi thao tác chờ CSDL đều chạy qua hàm này.
    // congViec là đoạn code cần chạy, được truyền vào dưới dạng hàm.
    protected async Task ThucHienAsync(Func<Task> congViec)
    {
        if (dangXuLy) return;
        dangXuLy = true;
        Enabled = false;
        UseWaitCursor = true;
        try
        {
            // await: chờ mà không làm treo cửa sổ.
            await congViec();
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            ThongBao("Thao tác cần kiểm tra.");
            string loi = LoiCsdl.BiTranhChap(ex)
                ? "Cửa sổ khác đang cập nhật dữ liệu này. Bấm Tải lại rồi kiểm tra trước khi thử lại."
                : ex.Message;
            MessageBox.Show(this, loi, "Quản lý rạp chiếu phim", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        finally
        {
            // finally luôn chạy, kể cả khi có lỗi, nên màn hình không bị khóa mãi.
            dangXuLy = false;
            if (!IsDisposed)
            {
                Enabled = true;
                UseWaitCursor = false;
            }
        }
    }

    // Ghi dữ liệu rồi nạp lại bảng. Nếu chỉ bước nạp lại lỗi, vẫn báo rằng dữ liệu đã được ghi.
    protected Task GhiRoiTaiLaiAsync(Func<Task> ghi, string thongBao) => ThucHienAsync(async () =>
    {
        await ghi();
        try
        {
            await TaiDuLieuAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(thongBao + " Bấm Tải lại để cập nhật danh sách.", ex);
        }
        ThongBao(thongBao);
    });

    // Hỏi Có/Không trước khi xóa.
    protected bool XacNhan(string cauHoi) =>
        MessageBox.Show(this, cauHoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
