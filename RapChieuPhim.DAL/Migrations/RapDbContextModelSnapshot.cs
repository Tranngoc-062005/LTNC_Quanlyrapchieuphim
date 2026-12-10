using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace RapChieuPhim.DAL.Migrations;

[DbContext(typeof(RapDbContext))]
public sealed class RapDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => BanVe.BuildModelV2(modelBuilder);
}
