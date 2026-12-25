using GETTER.Infrastructure.Database;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Testcontainers.MsSql;

namespace GETTER.Api.Test;

public sealed class GetterApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string ConnectionStringVariable = "ConnectionStrings__GetterDB";

    private readonly MsSqlContainer _container =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        Environment.SetEnvironmentVariable(ConnectionStringVariable, _container.GetConnectionString());

        using IServiceScope scope = Services.CreateScope();
        AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (db.Database.GetConnectionString() != _container.GetConnectionString())
        {
            throw new InvalidOperationException("Api nie uzywa bazy z kontenera. Przerywam testy.");
        }

        await db.Database.MigrateAsync();
    }
    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        Environment.SetEnvironmentVariable(ConnectionStringVariable, null);
        await _container.DisposeAsync();
    }
}
