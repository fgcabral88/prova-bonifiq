using ProvaPub.Application.DTOs.Product;
using ProvaPub.Application.DTOs.Pagination;

namespace ProvaPub.Domain.Interfaces.Services.Product
{
    public interface IProductService
    {
        PagedListDto<ProductDto> ListProducts(int page);
    }
}
