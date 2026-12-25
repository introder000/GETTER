namespace GETTER.Web.Clients;

public sealed record WarehouseDto(
    Guid Id,
    string Name,
    string Symbol,
    string Type,
    string? Description,
    string? Address,
    bool IsActive);
