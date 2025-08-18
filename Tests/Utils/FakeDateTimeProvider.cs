using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Tests.Utils
{
    public class FakeDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; }
        public FakeDateTimeProvider(DateTime utcNow) => UtcNow = utcNow;
    }
}
