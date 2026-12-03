using System;
using System.Collections.Generic;
using System.Text;

namespace Tsebo.Tests
{
    [CollectionDefinition(name: "ApplicationFactoryCollection")]
    public class FactoryFixture : ICollectionFixture<CustomWebApplicationFactory>
    {
    }
}
