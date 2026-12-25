using GETTER.Application.Warehouses.CreateWarehouse;
using GETTER.Application.Warehouses.GetWarehouses;
using GETTER.Domain.Warehouses;
using GETTER.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace GETTER.Api.Test;

[Collection(ApiCollection.Name)]
public class WarehousesEndpointTests
{
    private readonly GetterApiFactory _factory;
    private readonly HttpClient _client;

    public WarehousesEndpointTests(GetterApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_WithValidCommand_ShouldReturnOkAndAppearOnList()
    {
        // Arrange
        await ResetDatabaseAsync();
        var command = CreateCommand("gl-01");

        // Act
        HttpResponseMessage postResponse = await _client.PostAsJsonAsync("api/warehouses", command);
        List<WarehouseDto>? warehouses = await _client.GetFromJsonAsync<List<WarehouseDto>>("api/warehouses");

        // Assert
        Assert.Equal(HttpStatusCode.OK, postResponse.StatusCode);
        Assert.NotNull(warehouses);
        WarehouseDto warehouse = Assert.Single(warehouses);
        Assert.Equal("Glowny", warehouse.Name);
        Assert.Equal("GL-01", warehouse.Symbol);
    }

    [Fact]
    public async Task Post_WithExistingSymbol_ShouldReturnConflict()
    {
        // Arrange
        await ResetDatabaseAsync();
        await _client.PostAsJsonAsync("api/warehouses", CreateCommand("gl-01"));

        // Act
        HttpResponseMessage secondResponse = await _client.PostAsJsonAsync("api/warehouses", CreateCommand("GL-01"));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    private static CreateWarehouseCommand CreateCommand(string symbol)
    {
        return new CreateWarehouseCommand
        {
            Name = "Glowny",
            Symbol = symbol,
            Type = WarehouseType.Physical,
            IsActive = true,
            Description = null,
            Address = null
        };
    }
    private async Task ResetDatabaseAsync()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Warehouses.ExecuteDeleteAsync();
    }
}
