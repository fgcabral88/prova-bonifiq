using ProvaPub.Domain.Interfaces;

namespace ProvaPub.Tests.Utils.Interfaces
{
    public interface IDateTimeProviderFactory
    {
        IDateTimeProvider Create(DateTime utcNow);
    }
}
