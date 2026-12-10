using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RapChieuPhim.Business;
using RapChieuPhim.DAL;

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

static void Kiem(bool dung, string noiDung)
{
    if (!dung) throw new Exception("LỖI · " + noiDung);
    Console.WriteLine("OK · " + noiDung);
}
