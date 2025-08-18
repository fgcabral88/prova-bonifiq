using ProvaPub.Domain.Models;
using ProvaPub.Application.Helpers;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Application.DTOs.Product;
using ProvaPub.Infrastructure.Repository;
using ProvaPub.Application.DTOs.Pagination;
using ProvaPub.Domain.Interfaces.Services.Product;

namespace ProvaPub.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly TestDbContext _ctx;
        private const int PageSize = 10;

        public ProductService(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public PagedListDto<ProductDto> ListProducts(int page)
        {
            if (page <= 0)
                page = 1;

            var query = _ctx.Products
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Select(p => p);

            return PaginationHelper.CreatePagedResult<Product, ProductDto>(query, page, PageSize, p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name
            });
        }
    }
}
