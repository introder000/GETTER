using System;
using System.Collections.Generic;
using System.Text;

namespace GETTER.Api.Test;

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<GetterApiFactory>
{
    public const string Name = "Api";
}
