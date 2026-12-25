using GETTER.Application.Warehouses;
using GETTER.Application.Warehouses.GetWarehouses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Infrastructure.Database.Repositories;

internal sealed class WarehouseReadRepository : IWarehouseReadRepository
{
    private readonly AppDbContext _db;
    public WarehouseReadRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return 
            await _db.Warehouses.AsNoTracking().OrderBy(w => w.Name).Select(w => new WarehouseDto(
                w.Id,
                w.Name,
                w.Symbol.Value,
                w.Type.ToString(),
                w.Description,
                w.Address,
                w.IsActive)).ToListAsync(cancellationToken);
    }
    public async Task<WarehouseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return
            await _db.Warehouses.AsNoTracking()
                .Where(w => w.Id == id)
                .Select(w => new WarehouseDto(
                w.Id,
                w.Name,
                w.Symbol.Value,
                w.Type.ToString(),
                w.Description,
                w.Address,
                w.IsActive))
                .FirstOrDefaultAsync(cancellationToken);
    }
}
