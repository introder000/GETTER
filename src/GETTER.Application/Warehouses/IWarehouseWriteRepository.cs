using GETTER.Domain.Warehouses;

namespace GETTER.Application.Warehouses;

public interface IWarehouseWriteRepository
{
    Task<bool> SymbolExistsAsync(WarehouseSymbol symbol, CancellationToken cancellationToken);
    void Add(Warehouse warehouse);
    void Remove(Warehouse warehouse);
    Task<Warehouse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
