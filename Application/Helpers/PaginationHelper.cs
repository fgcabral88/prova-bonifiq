using ProvaPub.Application.DTOs.Pagination;

namespace ProvaPub.Application.Helpers
{
    public static class PaginationHelper
    {
        public static PagedListDto<TDto> CreatePagedResult<TEntity, TDto>(IQueryable<TEntity> query, int page, int pageSize, Func<TEntity, TDto> selector)
        {
            if (page <= 0) 
                page = 1;

            if (pageSize <= 0) 
                pageSize = 10;

            var totalCount = query.Count();

            var skip = (page - 1) * pageSize;

            var items = query
                .Skip(skip)
                .Take(pageSize)
                .AsEnumerable() 
                .Select(selector)
                .ToList();

            return new PagedListDto<TDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items,
                HasNext = page * pageSize < totalCount
            };
        }
    }
}
