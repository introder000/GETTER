using GETTER.Application.Common;
using GETTER.Domain.Common;
using GETTER.Domain.Warehouses;

namespace GETTER.Application.Warehouses.CreateWarehouse;

public sealed record CreateWarehouseCommand
{
    public string? Name { get; init; }
    public string? Symbol { get; init; }
    public WarehouseType Type { get; init; }
    public bool IsActive { get; init; }
    public string? Description { get; init; }
    public string? Address { get; init; }
}

public sealed class CreateWarehouseCommandHandler
{
    private readonly IWarehouseWriteRepository _warehouseRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateWarehouseCommandHandler(IWarehouseWriteRepository warehouseRepository, IUnitOfWork unitOfWork)
    {
        _warehouseRepository = warehouseRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateWarehouseCommand command, CancellationToken cancellationToken)
    {
        try
        {
            WarehouseSymbol symbol = WarehouseSymbol.Create(command.Symbol);

            bool exists = await _warehouseRepository.SymbolExistsAsync(symbol, cancellationToken);

            if (exists) {
                return Result<Guid>.Failure(WarehouseErrors.WarehouseSymbolAlreadyExists);
            }

            var warehouse = Warehouse.Create(command.Name, symbol, command.Type, command.IsActive, command.Description, command.Address);

            _warehouseRepository.Add(warehouse);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(warehouse.Id);
        }
        catch (DomainException ex)
        {
            Result<Guid> res = Result<Guid>.Failure(ex.Error);
            return res;
            
        }
    }
}