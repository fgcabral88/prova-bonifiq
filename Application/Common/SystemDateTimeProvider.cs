using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Application.Common
{
    public class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
