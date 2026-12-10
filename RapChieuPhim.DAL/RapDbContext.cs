using Microsoft.EntityFrameworkCore;
using RapChieuPhim.DAL.Entities;

namespace RapChieuPhim.DAL;

public class RapDbContext(DbContextOptions<RapDbContext> options) : DbContext(options)
{
    public DbSet<Phim> Phim => Set<Phim>();
    public DbSet<Phong> Phong => Set<Phong>();
    public DbSet<Ghe> Ghe => Set<Ghe>();
    public DbSet<SuatChieu> SuatChieu => Set<SuatChieu>();

    public DbSet<Ve> Ve => Set<Ve>();
    public DbSet<ThanhToan> ThanhToan => Set<ThanhToan>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var phim = model.Entity<Phim>();
        phim.ToTable("Phim", t => t.HasCheckConstraint("CK_Phim_ThoiLuong", "[ThoiLuongPhut] BETWEEN 1 AND 1440"));
        phim.Property(p => p.TenPhim).HasMaxLength(150);
        phim.Property(p => p.PhienBan).IsRowVersion();

        var phong = model.Entity<Phong>();
        phong.ToTable("Phong", t => t.HasCheckConstraint("CK_Phong_KichThuoc",
            "[SoHang] BETWEEN 1 AND 26 AND [SoGheMoiHang] BETWEEN 1 AND 50"));
        phong.Property(p => p.TenPhong).HasMaxLength(60);
        phong.HasIndex(p => p.TenPhong).IsUnique();

        var ghe = model.Entity<Ghe>();
        ghe.ToTable("Ghe");
        ghe.Property(g => g.KyHieu).HasMaxLength(4);
        ghe.HasIndex(g => new { g.PhongId, g.KyHieu }).IsUnique();
        ghe.HasOne<Phong>().WithMany().HasForeignKey(g => g.PhongId).OnDelete(DeleteBehavior.Restrict);

        var suat = model.Entity<SuatChieu>();
        suat.ToTable("SuatChieu", t => t.HasCheckConstraint("CK_SuatChieu_Gio", "[KetThuc] > [BatDau]"));
        suat.HasOne<Phim>().WithMany().HasForeignKey(s => s.PhimId).OnDelete(DeleteBehavior.Restrict);
        suat.HasOne<Phong>().WithMany().HasForeignKey(s => s.PhongId).OnDelete(DeleteBehavior.Restrict);
        suat.HasIndex(s => new { s.PhongId, s.BatDau });

        var ve = model.Entity<Ve>();
        ve.ToTable("Ve", t => t.HasCheckConstraint("CK_Ve_GiaVe", "[GiaVe] > 0"));
        ve.Property(v => v.TenKhach).HasMaxLength(100);
        ve.HasIndex(v => new { v.SuatChieuId, v.GheId }).IsUnique();
        ve.HasOne<SuatChieu>().WithMany().HasForeignKey(v => v.SuatChieuId).OnDelete(DeleteBehavior.Restrict);
        ve.HasOne<Ghe>().WithMany().HasForeignKey(v => v.GheId).OnDelete(DeleteBehavior.Restrict);

        var thu = model.Entity<ThanhToan>();
        thu.ToTable("ThanhToan");
        thu.HasKey(t => t.VeId);
        thu.Property(t => t.VeId).ValueGeneratedNever();
        thu.HasOne<Ve>().WithOne().HasForeignKey<ThanhToan>(t => t.VeId).OnDelete(DeleteBehavior.Restrict);
    }
}
