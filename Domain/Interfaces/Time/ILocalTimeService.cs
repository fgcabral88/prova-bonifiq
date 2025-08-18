namespace ProvaPub.Domain.Interfaces.Time
{
    public interface ILocalTimeService
    {
        DateTime ConvertUtcToBrazilTime(DateTime utcDateTime); 
    }
}
