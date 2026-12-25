using GETTER.Application.Common;
using GETTER.Domain.Common;
using GETTER.Domain.Warehouses;

namespace GETTER.Application.Warehouses.EditWarehouse;

public sealed record EditWarehouseCommand
{
    public Guid Id { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Address { get; init; }
}

public sealed class EditWarehouseCommandHandler
{
    private readonly IWarehouseWriteRepository _warehouseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public EditWarehouseCommandHandler(IWarehouseWriteRepository warehouseWriteRepository, IUnitOfWork unitOfWork)
    {
        _warehouseRepository = warehouseWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(EditWarehouseCommand command, CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await _warehouseRepository.GetByIdAsync(command.Id, cancellationToken);

        if (warehouse is null)
        {
            return Result<Guid>.Failure(WarehouseErrors.WarehouseNotFound);
        }

        try
        {
            warehouse.Edit(command.Name, command.Description, command.Address);
        }
        catch (DomainException ex)
        {
            return Result<Guid>.Failure(ex.Error);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(warehouse.Id);
    }
}
