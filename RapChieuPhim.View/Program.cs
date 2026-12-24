using System.Configuration;
using System.Globalization;
using RapChieuPhim.Business;
using RapChieuPhim.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace RapChieuPhim.View;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("vi-VN");
        ApplicationConfiguration.Initialize();
        var ketNoi = ConfigurationManager.ConnectionStrings["RapDb"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(ketNoi))
        {
            MessageBox.Show("Thiếu chuỗi kết nối RapDb trong App.config.", "Quản lý rạp chiếu phim");
            return;
        }
        var services = new ServiceCollection();
        services.AddDbContextFactory<RapDbContext>(o => o.UseSqlServer(ketNoi));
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
        using var provider = services.BuildServiceProvider();
        Application.Run(provider.GetRequiredService<FrmChinh>());
    }
}
