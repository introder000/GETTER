using GETTER.Application.Warehouses;
using GETTER.Domain.Warehouses;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace GETTER.Infrastructure.Database.Repositories;

internal sealed class WarehouseWriteRepository : IWarehouseWriteRepository
{
    private readonly AppDbContext _db;

    public WarehouseWriteRepository(AppDbContext db)
    {
        _db = db;
    }
    public void Add(Warehouse warehouse)
    {
        _db.Warehouses.Add(warehouse);
    }
    public void Remove(Warehouse warehouse)
    {
        _db.Warehouses.Remove(warehouse);
    }
    public Task<bool> SymbolExistsAsync(WarehouseSymbol symbol, CancellationToken cancellationToken)
    {
        return _db.Warehouses.AnyAsync(w => w.Symbol == symbol, cancellationToken);
    }

    public Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Warehouses.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }
}
