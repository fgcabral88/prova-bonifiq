using ProvaPub.Domain.Interfaces;
using ProvaPub.Tests.Utils.Interfaces;

namespace ProvaPub.Tests.Utils
{
    public class DateTimeProviderFactory : IDateTimeProviderFactory
    {
        public IDateTimeProvider Create(DateTime utcNow) => new FakeDateTimeProvider(utcNow);
    }
}
