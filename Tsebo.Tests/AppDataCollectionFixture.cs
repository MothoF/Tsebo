using System;
using System.Collections.Generic;
using System.Text;

namespace Tsebo.Tests
{
    [CollectionDefinition(name: "ApplicationDataCollection")]
    public class AppDataCollectionFixture : ICollectionFixture<AppDataFixture>
    {
    }
}
