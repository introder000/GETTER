using GETTER.Application.Common;
using GETTER.Domain.Common;
using GETTER.Domain.Warehouses;

namespace GETTER.Application.Warehouses.DeleteWarehouse;

public sealed class DeleteWarehouseCommandHandler
{
    private IWarehouseWriteRepository _warehouseWriteRepository;
    private IUnitOfWork _unitOfWork;
    public DeleteWarehouseCommandHandler(IWarehouseWriteRepository warehouseWriteRepository, IUnitOfWork unitOfWork)
    {
        _warehouseWriteRepository = warehouseWriteRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<Guid>> Handle(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            Warehouse? warehouse = await _warehouseWriteRepository.GetByIdAsync(id, cancellationToken);
            
            if (warehouse is null)
                return Result<Guid>.Failure(WarehouseErrors.WarehouseNotFound);

            _warehouseWriteRepository.Remove(warehouse);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(id);
        }
        catch(DomainException ex)
        {
            Result<Guid> res = Result<Guid>.Failure(ex.Error);
            return res;
        }
        // komentarz
    }
}
