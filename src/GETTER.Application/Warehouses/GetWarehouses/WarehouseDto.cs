using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Warehouses.GetWarehouses;

//Skrocony zapis od .NET 5 i C# 9

//public sealed record WarehouseDto(
//    Guid Id,
//    string Name,
//    string Symbol,
//    string Type,
//    string? Description,
//    string? Address,
//    bool IsActive);


public sealed record WarehouseDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public string Symbol {  get; init; }
    public string Type { get; init; }
    public string? Description { get; init; }
    public string? Address { get; init; }
    public bool IsActive { get; init; }

    public WarehouseDto(Guid id, string name, string symbol, string type, string? description, string? address, bool isActive)
    {
        Id = id;
        Name = name;
        Symbol = symbol;
        Type = type;
        Description = description;
        Address = address;
        IsActive = isActive;
    }
}