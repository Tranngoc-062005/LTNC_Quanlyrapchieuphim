using Microsoft.EntityFrameworkCore;

namespace RapChieuPhim.DAL.Migrations;

// Mô hình cố định của migration KhoiTao.
internal static class MoHinhKhoiTao
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("RapChieuPhim.DAL.Entities.Phim", b =>
        {
            var id = b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(id);
            b.Property<string>("TenPhim").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<int>("ThoiLuongPhut").HasColumnType("int");
            b.Property<byte[]>("PhienBan").IsRequired().IsConcurrencyToken().ValueGeneratedOnAddOrUpdate().HasColumnType("rowversion");
            b.HasKey("Id");
            b.ToTable("Phim", t => t.HasCheckConstraint("CK_Phim_ThoiLuong", "[ThoiLuongPhut] BETWEEN 1 AND 1440"));
        });

        modelBuilder.Entity("RapChieuPhim.DAL.Entities.Phong", b =>
        {
            var id = b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(id);
            b.Property<string>("TenPhong").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.Property<int>("SoHang").HasColumnType("int");
            b.Property<int>("SoGheMoiHang").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("TenPhong").IsUnique();
            b.ToTable("Phong", t => t.HasCheckConstraint("CK_Phong_KichThuoc", "[SoHang] BETWEEN 1 AND 26 AND [SoGheMoiHang] BETWEEN 1 AND 50"));
        });

        modelBuilder.Entity("RapChieuPhim.DAL.Entities.Ghe", b =>
        {
            var id = b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(id);
            b.Property<int>("PhongId").HasColumnType("int");
            b.Property<string>("KyHieu").IsRequired().HasMaxLength(4).HasColumnType("nvarchar(4)");
            b.HasKey("Id");
            b.HasIndex("PhongId", "KyHieu").IsUnique();
            b.ToTable("Ghe");
        });

        modelBuilder.Entity("RapChieuPhim.DAL.Entities.SuatChieu", b =>
        {
            var id = b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(id);
            b.Property<int>("PhimId").HasColumnType("int");
            b.Property<int>("PhongId").HasColumnType("int");
            b.Property<DateTime>("BatDau").HasColumnType("datetime2");
            b.Property<DateTime>("KetThuc").HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("PhimId");
            b.HasIndex("PhongId", "BatDau");
            b.ToTable("SuatChieu", t => t.HasCheckConstraint("CK_SuatChieu_Gio", "[KetThuc] > [BatDau]"));
        });

        modelBuilder.Entity("RapChieuPhim.DAL.Entities.Ghe", b =>
        {
            b.HasOne("RapChieuPhim.DAL.Entities.Phong", null).WithMany().HasForeignKey("PhongId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
        });

        modelBuilder.Entity("RapChieuPhim.DAL.Entities.SuatChieu", b =>
        {
            b.HasOne("RapChieuPhim.DAL.Entities.Phim", null).WithMany().HasForeignKey("PhimId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasOne("RapChieuPhim.DAL.Entities.Phong", null).WithMany().HasForeignKey("PhongId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}
