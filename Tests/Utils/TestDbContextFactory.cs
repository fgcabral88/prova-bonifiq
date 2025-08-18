using Microsoft.EntityFrameworkCore;
using ProvaPub.Tests.Utils.Interfaces;
using ProvaPub.Infrastructure.Repository;

namespace ProvaPub.Tests.Utils
{
    public class TestDbContextFactory : ITestDbContextFactory
    {
        public TestDbContext Create(string dbName)
        {
            var options = new DbContextOptionsBuilder<TestDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new TestDbContext(options);
        }
    }
}
