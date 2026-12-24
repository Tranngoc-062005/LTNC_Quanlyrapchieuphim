using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RapChieuPhim.Business;
using RapChieuPhim.DAL;
using RapChieuPhim.Entities;

// Chỉ tạo và dọn CSDL mới mang tên ngẫu nhiên dành riêng cho lượt kiểm thử này.
var chuoi = new SqlConnectionStringBuilder
{
    DataSource = args.Length == 0 ? @"(localdb)\MSSQLLocalDB" : args[0],
    InitialCatalog = "Rap_Test_" + Guid.NewGuid().ToString("N"),
    IntegratedSecurity = true, TrustServerCertificate = true
};
var options = new DbContextOptionsBuilder<RapDbContext>().UseSqlServer(chuoi.ConnectionString).Options;
var dichVu = new RapService(() => new RapDal(new RapDbContext(options)));
await using var db = new RapDbContext(options);
bool daTao = false;
try
{
    // Tạo dữ liệu bằng đúng schema mốc 01, rồi nâng lên mốc 02.
    await db.GetService<IMigrator>().MigrateAsync("20261208000100_KhoiTao");
    daTao = true;
    await dichVu.LuuPhimAsync(null, "Phim kiểm thử", 90);
    await dichVu.TaoPhongAsync("P1", 2, 3);
    await dichVu.KhoiTaoAsync();
    var phim = (await dichVu.LayPhimAsync()).Single();
    var phong = (await dichVu.LayPhongAsync()).Single();
    var ngay = DateTime.Today.AddDays(2).AddHours(18);
    await dichVu.XepSuatAsync(phim.Id, phong.Id, ngay);
    await dichVu.XepSuatAsync(phim.Id, phong.Id, ngay.AddHours(2));
    var lich = await dichVu.LayLichAsync();
    Kiem(lich.Count == 2, "Nâng cấp giữ phim, phòng và cho phép xếp lịch.");
    Kiem(!await ThuAsync(() => dichVu.XepSuatAsync(phim.Id, phong.Id, ngay.AddMinutes(10))), "Chặn lịch trùng.");
    int s1 = lich[0].Id, s2 = lich[1].Id;
    var ghe = await dichVu.LayGheTheoSuatAsync(s1);
    Kiem(ghe.Count == 6, "Phòng 2 × 3 có sáu ghế.");
    async Task<DongGhe> TaiGhe(int suat, int id) => (await dichVu.LayGheTheoSuatAsync(suat)).Single(g => g.GheId == id);
    async Task<DongDoanhThu> Tong() => (await dichVu.LayDoanhThuAsync()).Single();
    int a1 = ghe[0].GheId, a2 = ghe[1].GheId, a3 = ghe[2].GheId;
    await dichVu.GhiNhanVeAsync(s1, a1, null, ThaoTacVe.Dat, "An", 70000);
    var giu = await TaiGhe(s1, a1);
    Kiem(giu.TrangThai == "Đã đặt" && (await Tong()).DoanhThu == 0, "Đặt ghế chưa phát sinh doanh thu.");
    await dichVu.GhiNhanVeAsync(s1, a1, giu.VeId, ThaoTacVe.Ban, "An", 90000);
    Kiem((await Tong()).DoanhThu == 70000, "Thu đúng giá đã đặt.");
    Kiem(!await ThuAsync(() => dichVu.GhiNhanVeAsync(s1, a1, giu.VeId, ThaoTacVe.Ban, "An", 70000)), "Chặn thu lần hai.");
    await dichVu.GhiNhanVeAsync(s2, a1, null, ThaoTacVe.Ban, "", 70000);
    Kiem((await Tong()).DoanhThu == 140000, "Cùng ghế ở suất khác bán được.");
    await dichVu.GhiNhanVeAsync(s1, a2, null, ThaoTacVe.Dat, "Bình", 70000);
    var giuCu = await TaiGhe(s1, a2);
    await dichVu.GhiNhanVeAsync(s1, a2, giuCu.VeId, ThaoTacVe.HuyDat, "", 0);
    await dichVu.GhiNhanVeAsync(s1, a2, null, ThaoTacVe.Dat, "Chi", 70000);
    Kiem(!await ThuAsync(() => dichVu.GhiNhanVeAsync(s1, a2, giuCu.VeId, ThaoTacVe.Ban, "", 70000)),
        "Cửa sổ cũ không thể bán nhầm vé vừa được người khác đặt lại.");

    // Gây lỗi có kiểm soát trong CSDL thử để quan sát rollback sau bước thêm vé.
    await db.Database.ExecuteSqlRawAsync("""
        CREATE TRIGGER dbo.KiemThu_LoiThu ON dbo.ThanhToan AFTER INSERT AS
        BEGIN
            THROW 51000, 'Kiem thu rollback', 1;
        END
        """);
    bool loiThu = false;
    try { await dichVu.GhiNhanVeAsync(s1, a3, null, ThaoTacVe.Ban, "", 70000); }
    catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 51000 or 334 }) { loiThu = true; }
    await db.Database.ExecuteSqlRawAsync("DROP TRIGGER dbo.KiemThu_LoiThu");
    Kiem(loiThu && (await TaiGhe(s1, a3)).VeId == null && (await Tong()).DoanhThu == 140000,
        "Ghi khoản thu lỗi thì vé mới cũng được hoàn tác.");

    Task<bool> BanMotLan() => ThuAsync(() => dichVu.GhiNhanVeAsync(s1, a3, null, ThaoTacVe.Ban, "", 70000));
    var haiQuay = await Task.WhenAll(BanMotLan(), BanMotLan());
    var cuoi = await Tong();
    Kiem(haiQuay.Count(ok => ok) == 1 && cuoi.SoVe == 3 && cuoi.DoanhThu == 210000,
        "Hai quầy tranh một ghế chỉ tạo một khoản thu.");

    // Các hàm chuỗi tự viết.
    Kiem(XuLyChuoi.CatKhoangTrang(" \t Mùa hè  năm ấy \n") == "Mùa hè  năm ấy" && XuLyChuoi.CatKhoangTrang("   ") == ""
        && XuLyChuoi.CatKhoangTrang("") == "", "Tự cắt khoảng trắng hai đầu.");
    Kiem(XuLyChuoi.ChuaTuKhoa("Đường Về Phố Cũ", "đường") && XuLyChuoi.ChuaTuKhoa("Phố Cũ", "cũ") && XuLyChuoi.ChuaTuKhoa("aab", "ab")
        && XuLyChuoi.ChuaTuKhoa("An", "") && !XuLyChuoi.ChuaTuKhoa("An", "Anh") && !XuLyChuoi.ChuaTuKhoa("", "a"), "Tự tìm từ khóa, không phân biệt hoa thường.");
    Kiem(XuLyChuoi.BangNhau("a1", "A1") && !XuLyChuoi.BangNhau("A10", "A1"), "Tự so sánh ký hiệu ghế.");

    // Phim: tìm kiếm và kiểm tra dữ liệu.
    await dichVu.LuuPhimAsync(null, "Chuyến tàu đêm", 100);
    Kiem((await dichVu.LayPhimAsync("tàu")).Single().TenPhim == "Chuyến tàu đêm"
        && (await dichVu.LayPhimAsync("khong co")).Count == 0, "Tìm phim theo một phần tên.");
    Kiem(await BiChanAsync(() => dichVu.LuuPhimAsync(null, "   ", 90)) == "Phải nhập tên phim.",
        "Chặn phim không có tên.");
    Kiem(await BiChanAsync(() => dichVu.LuuPhimAsync(null, new string('a', 151), 90)) != null
        && await BiChanAsync(() => dichVu.LuuPhimAsync(null, "X", 0)) != null
        && await BiChanAsync(() => dichVu.TaoPhongAsync("X", 27, 1)) != null
        && await BiChanAsync(() => dichVu.TaoPhongAsync("X", 1, 51)) != null
        && await BiChanAsync(() => dichVu.GhiNhanVeAsync(s2, a2, null, ThaoTacVe.Ban, "", 0)) != null, "Chặn dữ liệu ngoài giới hạn.");
    var phim2 = (await dichVu.LayPhimAsync("tàu")).Single();

    // Lịch chiếu: quá khứ, lọc, sửa, xóa.
    Kiem(!await ThuAsync(() => dichVu.XepSuatAsync(phim.Id, phong.Id, DateTime.Now.AddMinutes(-5))),
        "Chặn xếp suất ở quá khứ.");
    var ngaySau = ngay.AddDays(1);
    await dichVu.XepSuatAsync(phim2.Id, phong.Id, ngaySau);
    var s3 = (await dichVu.LayLichAsync(ngaySau)).Single();
    Kiem((await dichVu.LayLichAsync(ngay)).Count == 2 && (await dichVu.LayLichAsync(null, "tàu")).Single().Id == s3.Id
        && (await dichVu.LayLichAsync(ngay, "tàu")).Count == 0, "Lọc lịch theo ngày và tên phim.");
    await dichVu.SuaSuatAsync(s3.Id, phim2.Id, phong.Id, ngaySau.AddMinutes(30));
    s3 = (await dichVu.LayLichAsync(ngaySau)).Single();
    Kiem(s3.BatDau == ngaySau.AddMinutes(30) && s3.KetThuc == ngaySau.AddMinutes(130),
        "Sửa giờ chồng lên chính suất đó và tính lại giờ kết thúc.");
    Kiem(!await ThuAsync(() => dichVu.SuaSuatAsync(s3.Id, phim2.Id, phong.Id, ngay)), "Sửa sang giờ trùng suất khác bị chặn.");
    Kiem(!await ThuAsync(() => dichVu.SuaSuatAsync(s1, phim.Id, phong.Id, ngay.AddDays(5)))
        && !await ThuAsync(() => dichVu.XoaSuatAsync(s1)), "Suất đã có vé không sửa, không xóa được.");
    await dichVu.XoaSuatAsync(s3.Id);
    Kiem((await dichVu.LayLichAsync()).Count == 2, "Xóa suất chưa có vé.");

    // Phòng và ghế: tìm, đổi tên, xóa cùng ghế.
    await dichVu.TaoPhongAsync("P2", 2, 10);
    var p2 = (await dichVu.LayPhongAsync("P2")).Single();
    Kiem((await dichVu.LayGheAsync(p2.Id)).Select(g => g.KyHieu).Take(10).Last() == "A10", "Ghế A10 xếp sau A9.");
    Kiem(!await ThuAsync(() => dichVu.DoiTenPhongAsync(p2.Id, "P1")), "Đổi sang tên phòng đã có bị chặn.");
    await dichVu.DoiTenPhongAsync(p2.Id, "Phòng VIP");
    Kiem((await dichVu.LayPhongAsync("vip")).Single().Id == p2.Id, "Đổi tên rồi tìm lại phòng.");
    await dichVu.XoaPhongAsync(p2.Id);
    Kiem((await dichVu.LayPhongAsync()).Count == 1 && (await dichVu.LayGheAsync(p2.Id)).Count == 0,
        "Xóa phòng kèm toàn bộ ghế.");
    Kiem(!await ThuAsync(() => dichVu.XoaPhongAsync(phong.Id)) && (await dichVu.LayGheAsync(phong.Id)).Count == 6,
        "Phòng đã có suất thì giữ nguyên phòng và ghế.");

    // Doanh thu theo khoảng ngày thu tiền.
    async Task<long> ThuTuDen(DateTime? tu, DateTime? den) => (await dichVu.LayDoanhThuAsync(tu, den)).Sum(d => d.DoanhThu);
    var homNay = DateTime.Today;
    Kiem(await ThuTuDen(homNay.AddDays(-1), homNay.AddDays(1)) == 210000 && await ThuTuDen(null, homNay.AddDays(-2)) == 0
        && await ThuTuDen(homNay.AddDays(2), null) == 0, "Doanh thu lọc theo khoảng ngày.");
    Kiem(await BiChanAsync(() => dichVu.LayDoanhThuAsync(homNay, homNay.AddDays(-1))) != null, "Chặn khoảng ngày ngược.");

    // Xuất Excel rồi đọc lại tệp để đối chiếu dòng Tổng.
    string tepBaoCao = Path.Combine(Path.GetTempPath(), $"DoanhThu_{Guid.NewGuid():N}.xlsx");
    try
    {
        await dichVu.XuatDoanhThuAsync(tepBaoCao);
        using (var tep = new ClosedXML.Excel.XLWorkbook(tepBaoCao))
        {
            var dongTong = tep.Worksheet(1).LastRowUsed()!;
            Kiem(dongTong.Cell(1).GetString() == "Tổng" && dongTong.Cell(2).GetValue<int>() == 3
                && dongTong.Cell(3).GetValue<long>() == 210000, "Tệp Excel có đúng tổng vé và tổng tiền.");
        }
        using (File.Open(tepBaoCao, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Kiem(!await ThuAsync(() => dichVu.XuatDoanhThuAsync(tepBaoCao)), "Tệp đang mở thì báo lỗi rõ ràng.");
    }
    finally
    {
        File.Delete(tepBaoCao);
    }
}
finally
{
    if (daTao) await db.Database.EnsureDeletedAsync();
}

static async Task<bool> ThuAsync(Func<Task> lenh)
{
    try { await lenh(); return true; }
    catch (InvalidOperationException ex) when (ex.GetType() == typeof(InvalidOperationException)) { return false; }
    catch (Exception ex) when (ex.GetBaseException() is SqlException { Number: 1205 or 2601 or 2627 }) { return false; }
}

static async Task<string?> BiChanAsync(Func<Task> lenh)
{
    try { await lenh(); return null; }
    catch (ArgumentException ex) { return ex.Message; }
}

static void Kiem(bool dung, string noiDung)
{
    if (!dung) throw new Exception("LỖI · " + noiDung);
    Console.WriteLine("OK · " + noiDung);
}
