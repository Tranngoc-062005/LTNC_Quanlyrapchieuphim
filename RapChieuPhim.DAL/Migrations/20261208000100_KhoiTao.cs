using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace RapChieuPhim.DAL.Migrations;

// Migration 1: tạo các bảng Phim, Phong, Ghe, SuatChieu.
[DbContext(typeof(RapDbContext))]
[Migration("20261208000100_KhoiTao")]
public sealed class KhoiTao : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE [Phim] (
                [Id] int IDENTITY(1,1) CONSTRAINT [PK_Phim] PRIMARY KEY,
                [TenPhim] nvarchar(150) NOT NULL,
                [ThoiLuongPhut] int NOT NULL,
                [PhienBan] rowversion NOT NULL,
                CONSTRAINT [CK_Phim_ThoiLuong] CHECK ([ThoiLuongPhut] BETWEEN 1 AND 1440)
            );

            CREATE TABLE [Phong] (
                [Id] int IDENTITY(1,1) CONSTRAINT [PK_Phong] PRIMARY KEY,
                [TenPhong] nvarchar(60) NOT NULL,
                [SoHang] int NOT NULL,
                [SoGheMoiHang] int NOT NULL,
                CONSTRAINT [CK_Phong_KichThuoc] CHECK
                    ([SoHang] BETWEEN 1 AND 26 AND [SoGheMoiHang] BETWEEN 1 AND 50)
            );
            CREATE UNIQUE INDEX [IX_Phong_TenPhong] ON [Phong] ([TenPhong]);

            CREATE TABLE [Ghe] (
                [Id] int IDENTITY(1,1) CONSTRAINT [PK_Ghe] PRIMARY KEY,
                [PhongId] int NOT NULL,
                [KyHieu] nvarchar(4) NOT NULL,
                CONSTRAINT [FK_Ghe_Phong_PhongId] FOREIGN KEY ([PhongId]) REFERENCES [Phong] ([Id])
            );
            CREATE UNIQUE INDEX [IX_Ghe_PhongId_KyHieu] ON [Ghe] ([PhongId], [KyHieu]);

            CREATE TABLE [SuatChieu] (
                [Id] int IDENTITY(1,1) CONSTRAINT [PK_SuatChieu] PRIMARY KEY,
                [PhimId] int NOT NULL,
                [PhongId] int NOT NULL,
                [BatDau] datetime2 NOT NULL,
                [KetThuc] datetime2 NOT NULL,
                CONSTRAINT [CK_SuatChieu_Gio] CHECK ([KetThuc] > [BatDau]),
                CONSTRAINT [FK_SuatChieu_Phim_PhimId] FOREIGN KEY ([PhimId]) REFERENCES [Phim] ([Id]),
                CONSTRAINT [FK_SuatChieu_Phong_PhongId] FOREIGN KEY ([PhongId]) REFERENCES [Phong] ([Id])
            );
            CREATE INDEX [IX_SuatChieu_PhimId] ON [SuatChieu] ([PhimId]);
            CREATE INDEX [IX_SuatChieu_PhongId_BatDau] ON [SuatChieu] ([PhongId], [BatDau]);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("SuatChieu");
        migrationBuilder.DropTable("Ghe");
        migrationBuilder.DropTable("Phong");
        migrationBuilder.DropTable("Phim");
    }

    protected override void BuildTargetModel(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
        => MoHinhKhoiTao.Build(modelBuilder);
}
