using GETTER.Application.Common;
using GETTER.Domain.Warehouses;

namespace GETTER.Application.Warehouses.GetWarehouses;

public sealed class GetWarehouseByIdQueryHandler
{
    private readonly IWarehouseReadRepository _warehouseReadRepository;

    public GetWarehouseByIdQueryHandler(IWarehouseReadRepository warehouseReadRepository)
    {
        _warehouseReadRepository = warehouseReadRepository;
    }

    public async Task<Result<WarehouseDto>> Handle(Guid id, CancellationToken cancellationToken)
    {
        WarehouseDto? warehouse = await _warehouseReadRepository.GetByIdAsync(id, cancellationToken);


        if (warehouse is null)
        {
            return Result<WarehouseDto>.Failure(WarehouseErrors.WarehouseNotFound);
        }

        return Result<WarehouseDto>.Success(warehouse);
    }
}
