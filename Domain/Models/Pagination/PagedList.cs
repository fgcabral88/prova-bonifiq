using System.Text.Json.Serialization;

namespace ProvaPub.Domain.Models
{
    public class PagedList<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public bool HasNext { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
