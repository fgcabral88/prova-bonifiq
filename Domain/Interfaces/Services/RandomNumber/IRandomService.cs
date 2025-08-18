using ProvaPub.Application.DTOs.RandomNumber;

namespace ProvaPub.Domain.Interfaces.Services
{
    public interface IRandomService
    {
        Task<RandomNumberDto> GetRandom();
    }
}
