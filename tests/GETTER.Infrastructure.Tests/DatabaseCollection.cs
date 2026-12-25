using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Infrastructure.Tests;

[CollectionDefinition(Name)]
public sealed class DatabaseCollection : ICollectionFixture<SqlServerFixture>
{
    public const string Name = "Database";
}
