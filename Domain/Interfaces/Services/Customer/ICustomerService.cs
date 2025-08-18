using ProvaPub.Application.DTOs.Customer;
using ProvaPub.Application.DTOs.Pagination;

namespace ProvaPub.Domain.Interfaces.Services.Customer
{
    public interface ICustomerService
    {
        PagedListDto<CustomerDto> ListCustomers(int page);
        Task<bool> CanPurchase(int customerId, decimal purchaseValue);
    }
}
