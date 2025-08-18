using ProvaPub.Infrastructure.Repository;

namespace ProvaPub.Tests.Utils.Interfaces
{
    public interface ITestDbContextFactory
    {
        TestDbContext Create(string dbName);
    }
}
