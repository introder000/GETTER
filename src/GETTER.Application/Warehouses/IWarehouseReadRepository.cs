using GETTER.Application.Warehouses.GetWarehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Warehouses;

public interface IWarehouseReadRepository
{
    Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<WarehouseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
