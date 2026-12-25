using GETTER.Application.Tests.Fakes;
using GETTER.Application.Warehouses.GetWarehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Application.Tests;

public class GetWarehousesQueryHandlerTests
{
    [Fact]
    public async Task Handle_WithExistingWarehouses_ShouldReturnAllOfThem()
    {
        var repository = new FakeWarehouseReadRepository();
        repository.Items.Add(new WarehouseDto(Guid.NewGuid(), "Glowny", "GL-01", "Physical", null, null, true));
        repository.Items.Add(new WarehouseDto(Guid.NewGuid(), "Zwroty", "ZW-01", "Physical", null, null, true));
        var handler = new GetWarehousesQueryHandler(repository);

        var result = await handler.Handle(CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Count);
    }

    [Fact]
    public async Task Handle_WithNoWarehouses_ShouldReturnSuccessWithEmptyList()
    {
        // Arrange
        var repository = new FakeWarehouseReadRepository();
        var handler = new GetWarehousesQueryHandler(repository);

        // Act
        var result = await handler.Handle(CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }
}
