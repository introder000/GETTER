using GETTER.Domain.Warehouses;
using GETTER.Infrastructure.Database;
using GETTER.Infrastructure.Database.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Infrastructure.Tests;

[Collection(DatabaseCollection.Name)]
public class WarehouseWriteRepositoryTests
{
    private readonly SqlServerFixture _fixture;

    public WarehouseWriteRepositoryTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SymbolExistsAsync_ShouldReturnTrueOnlyForSavedSymbol()
    {
        await using (AppDbContext arrangeDb = _fixture.CreateDbContext())
        {
            await arrangeDb.Warehouses.ExecuteDeleteAsync();
            var writeRepository = new WarehouseWriteRepository(arrangeDb);
            writeRepository.Add(Warehouse.Create("Glowny", WarehouseSymbol.Create("GL-01"), WarehouseType.Physical, true));
            await arrangeDb.SaveChangesAsync();
        }

        await using AppDbContext actDb = _fixture.CreateDbContext();
        var repository = new WarehouseWriteRepository(actDb);
        bool savedExists = await repository.SymbolExistsAsync(WarehouseSymbol.Create("gl-01"), CancellationToken.None);
        bool otherExists = await repository.SymbolExistsAsync(WarehouseSymbol.Create("ZW-01"), CancellationToken.None);

        Assert.True(savedExists);
        Assert.False(otherExists);
    }
    [Fact]
    public async Task SaveChangesAsync_WithDuplicateSymbol_ShouldThrowDbUpdateException()
    {
        // Arrange
        await using AppDbContext db = _fixture.CreateDbContext();
        await db.Warehouses.ExecuteDeleteAsync();
        var repository = new WarehouseWriteRepository(db);
        repository.Add(Warehouse.Create("Glowny", WarehouseSymbol.Create("GL-01"), WarehouseType.Physical, true));
        repository.Add(Warehouse.Create("Inny", WarehouseSymbol.Create("GL-01"), WarehouseType.Physical, true));

        // Act + Assert
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

}
