using GETTER.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Warehouses.GetWarehouses
{
    public sealed class GetWarehousesQueryHandler
    {
        private readonly IWarehouseReadRepository _warehouseReadRepository;
        public GetWarehousesQueryHandler(IWarehouseReadRepository warehouseReadRepository) 
        {
            _warehouseReadRepository = warehouseReadRepository;
        }
        public async Task<Result<IReadOnlyList<WarehouseDto>>> Handle(CancellationToken cancellationToken)
        {
            IReadOnlyList<WarehouseDto>? warehouses = 
                await _warehouseReadRepository.GetAllAsync(cancellationToken);
            
            return Result<IReadOnlyList<WarehouseDto>>.Success(warehouses);
        }
    }
}
 