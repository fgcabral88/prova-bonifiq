using Serilog;
using ProvaPub.Domain.Models;
using ProvaPub.Domain.Interfaces;
using ProvaPub.Application.Helpers;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.DTOs.Customer;
using ProvaPub.Infrastructure.Repository;
using ProvaPub.Application.DTOs.Pagination;
using ProvaPub.Application.Exceptions.Customer;
using ProvaPub.Domain.Interfaces.Services.Customer;

namespace ProvaPub.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly TestDbContext _ctx;
        private readonly IDateTimeProvider _clock;

        private const int PageSize = 10;

        public CustomerService(TestDbContext ctx, IDateTimeProvider clock)
        {
            _ctx = ctx;
            _clock = clock;
        }

        public PagedListDto<CustomerDto> ListCustomers(int page)
        {
            if (page <= 0) 
                page = 1;

            try
            {
                var query = _ctx.Customers
                    .AsNoTracking()
                    .OrderBy(c => c.Id)
                    .Select(c => c);

                return PaginationHelper.CreatePagedResult<Customer, CustomerDto>(query, page, PageSize, c => new CustomerDto
                {
                    Id = c.Id,
                    Name = c.Name
                });
            }
            catch (CustomerException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Falha ao listar customers. Página: {Page}", page);
                throw new CustomerOperationException("Erro ao recuperar lista de customers.", ex);
            }
        }

        public async Task<bool> CanPurchase(int customerId, decimal purchaseValue)
        {
            try
            {
                if (customerId <= 0)
                    throw new CustomerArgumentException("CustomerId must be greater than zero.");

                if (purchaseValue <= 0)
                    throw new CustomerArgumentException("Purchase value must be greater than zero.");

                var customer = await _ctx.Customers.FindAsync(customerId);

                if (customer is null)
                    throw new CustomerNotFoundException($"Customer Id {customerId} does not exist");

                var now = _clock.UtcNow;
                var baseDate = now.AddMonths(-1);

                var ordersInThisMonth = await _ctx.Orders
                    .CountAsync(s => s.CustomerId == customerId && s.OrderDate > baseDate);

                if (ordersInThisMonth > 0)
                    return false;

                var haveBoughtBefore = await _ctx.Customers
                    .CountAsync(s => s.Id == customerId && s.Orders != null && s.Orders.Any());

                if (haveBoughtBefore == 0 && purchaseValue > 100)
                    return false;

                var hour = now.Hour;
                var day = now.DayOfWeek;

                if (hour < 8 || hour > 18 || day == DayOfWeek.Saturday || day == DayOfWeek.Sunday)
                    return false;

                return true;
            }
            catch (CustomerArgumentException ex)
            {
                Log.Warning(ex, "Argumento inválido em CanPurchase. customerId={CustomerId}, purchaseValue={PurchaseValue}", customerId, purchaseValue);
                throw;
            }
            catch (CustomerNotFoundException ex)
            {
                Log.Warning(ex, "Cliente não encontrado em CanPurchase. customerId={CustomerId}", customerId);
                throw;
            }
            catch (CustomerException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erro inesperado ao avaliar CanPurchase para customerId={CustomerId}", customerId);
                throw new CustomerOperationException("Erro ao avaliar CanPurchase.", ex);
            }
        }
    }
}
