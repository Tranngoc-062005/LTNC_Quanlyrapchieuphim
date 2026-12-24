using System.Configuration;
using System.Globalization;
using RapChieuPhim.Business;
using RapChieuPhim.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace RapChieuPhim.View;

// Điểm bắt đầu của ứng dụng: đọc cấu hình, đăng ký Dependency Injection và mở form chính.
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Hiển thị ngày và số theo kiểu Việt Nam.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("vi-VN");
        ApplicationConfiguration.Initialize();
        // Lấy chuỗi kết nối trong App.config.
        var ketNoi = ConfigurationManager.ConnectionStrings["RapDb"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(ketNoi))
        {
            MessageBox.Show("Thiếu chuỗi kết nối RapDb trong App.config.", "Quản lý rạp chiếu phim");
            return;
        }
        // Đăng ký dịch vụ. Container sẽ tự tạo đối tượng và truyền vào constructor.
        var services = new ServiceCollection();
        services.AddDbContextFactory<RapDbContext>(o => o.UseSqlServer(ketNoi));
        // Business nhận hàm này để mở một DAL mới cho mỗi thao tác.
        services.AddSingleton<Func<IRapDal>>(sp =>
        {
            var factory = sp.GetRequiredService<IDbContextFactory<RapDbContext>>();
            return () => new RapDal(factory.CreateDbContext());
        });
        services.AddSingleton<IRapService, RapService>();
        services.AddTransient<UcPhim>();
        services.AddTransient<UcPhong>();
        services.AddTransient<UcLichChieu>();
        services.AddTransient<UcDoanhThu>();
        services.AddTransient<FrmChinh>();
        // Lấy FrmChinh từ container: các UserControl và IRapService được truyền vào tự động.
        using var provider = services.BuildServiceProvider();
        Application.Run(provider.GetRequiredService<FrmChinh>());
    }
}
