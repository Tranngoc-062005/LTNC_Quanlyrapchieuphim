using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace RapChieuPhim.DAL;

// Phần dùng chung. Truy vấn của từng chức năng nằm ở PhimDal, PhongDal, LichChieuDal, QuayVeDal, DoanhThuDal.
public sealed partial class RapDal : IRapDal
{
    private readonly RapDbContext db;

    public RapDal(RapDbContext db) => this.db = db;

    public Task KhoiTaoAsync() => db.Database.MigrateAsync();

    public Task<IDbContextTransaction> MoGiaoDichAsync() =>
        db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

    public void Dispose() => db.Dispose();
}
