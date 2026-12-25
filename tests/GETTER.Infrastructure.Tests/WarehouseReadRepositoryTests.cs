using GETTER.Application.Warehouses.GetWarehouses;
using GETTER.Domain.Warehouses;
using GETTER.Infrastructure.Database;
using GETTER.Infrastructure.Database.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace GETTER.Infrastructure.Tests;

[Collection(DatabaseCollection.Name)]
public class WarehouseReadRepositoryTests
{
    private readonly SqlServerFixture _fixture;

    public WarehouseReadRepositoryTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetAllAsync_WithSavedWarehouses_ShouldReturnThemOrderedByName()
    {
        await using (AppDbContext arrangeDb = _fixture.CreateDbContext())
        {
            await arrangeDb.Warehouses.ExecuteDeleteAsync();
            arrangeDb.Warehouses.Add(Warehouse.Create("Zwroty", WarehouseSymbol.Create("zw-01"), WarehouseType.Virtual, true));
            arrangeDb.Warehouses.Add(Warehouse.Create("Glowny", WarehouseSymbol.Create("gl-01"), WarehouseType.Physical, true));
            await arrangeDb.SaveChangesAsync();
        }

        await using AppDbContext actDb = _fixture.CreateDbContext();
        var repository = new WarehouseReadRepository(actDb);
        var result = await repository.GetAllAsync(CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Equal("Glowny", result[0].Name);
        Assert.Equal("GL-01", result[0].Symbol);
        Assert.Equal("Physical", result[0].Type);
        Assert.Equal("Zwroty", result[1].Name);
        Assert.Equal("Virtual", result[1].Type);
    }

    

}
