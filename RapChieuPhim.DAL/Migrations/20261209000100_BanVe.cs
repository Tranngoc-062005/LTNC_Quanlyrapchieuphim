using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace RapChieuPhim.DAL.Migrations;

// Migration 2: thêm bảng Ve và ThanhToan. Up là áp dụng, Down là quay lại.
[DbContext(typeof(RapDbContext))]
[Migration("20261209000100_BanVe")]
public sealed class BanVe : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE [Ve] (
                [Id] int IDENTITY(1,1) CONSTRAINT [PK_Ve] PRIMARY KEY,
                [SuatChieuId] int NOT NULL,
                [GheId] int NOT NULL,
                [GiaVe] int NOT NULL,
                [TenKhach] nvarchar(100) NOT NULL,
                CONSTRAINT [CK_Ve_GiaVe] CHECK ([GiaVe] > 0),
                CONSTRAINT [FK_Ve_SuatChieu_SuatChieuId] FOREIGN KEY ([SuatChieuId]) REFERENCES [SuatChieu] ([Id]),
                CONSTRAINT [FK_Ve_Ghe_GheId] FOREIGN KEY ([GheId]) REFERENCES [Ghe] ([Id])
            );
            CREATE UNIQUE INDEX [IX_Ve_SuatChieuId_GheId] ON [Ve] ([SuatChieuId], [GheId]);
            CREATE INDEX [IX_Ve_GheId] ON [Ve] ([GheId]);
            CREATE TABLE [ThanhToan] (
                [VeId] int NOT NULL CONSTRAINT [PK_ThanhToan] PRIMARY KEY,
                [LucThu] datetime2 NOT NULL,
                CONSTRAINT [FK_ThanhToan_Ve_VeId] FOREIGN KEY ([VeId]) REFERENCES [Ve] ([Id])
            );
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("ThanhToan");
        migrationBuilder.DropTable("Ve");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) => BuildModelV2(modelBuilder);

    internal static void BuildModelV2(ModelBuilder modelBuilder)
    {
        MoHinhKhoiTao.Build(modelBuilder);
        modelBuilder.Entity("RapChieuPhim.Entities.Ve", b =>
        {
            var id = b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(id);
            b.Property<int>("SuatChieuId").HasColumnType("int");
            b.Property<int>("GheId").HasColumnType("int");
            b.Property<int>("GiaVe").HasColumnType("int");
            b.Property<string>("TenKhach").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.HasKey("Id");
            b.HasIndex("GheId");
            b.HasIndex("SuatChieuId", "GheId").IsUnique();
            b.ToTable("Ve", t => t.HasCheckConstraint("CK_Ve_GiaVe", "[GiaVe] > 0"));
            b.HasOne("RapChieuPhim.Entities.SuatChieu", null).WithMany().HasForeignKey("SuatChieuId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.HasOne("RapChieuPhim.Entities.Ghe", null).WithMany().HasForeignKey("GheId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
        modelBuilder.Entity("RapChieuPhim.Entities.ThanhToan", b =>
        {
            b.Property<int>("VeId").ValueGeneratedNever().HasColumnType("int");
            b.Property<DateTime>("LucThu").HasColumnType("datetime2");
            b.HasKey("VeId");
            b.ToTable("ThanhToan");
            b.HasOne("RapChieuPhim.Entities.Ve", null).WithOne()
                .HasForeignKey("RapChieuPhim.Entities.ThanhToan", "VeId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}
