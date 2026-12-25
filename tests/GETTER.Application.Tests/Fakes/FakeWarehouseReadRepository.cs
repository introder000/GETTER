using GETTER.Application.Warehouses;
using GETTER.Application.Warehouses.GetWarehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Tests.Fakes;

public sealed class FakeWarehouseReadRepository : IWarehouseReadRepository
{
    public List<WarehouseDto> Items { get; } = new();
    public Task<IReadOnlyList<WarehouseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<WarehouseDto>>(Items);
    }
    public Task<WarehouseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Items.FirstOrDefault(w => w.Id == id));
    }

}

