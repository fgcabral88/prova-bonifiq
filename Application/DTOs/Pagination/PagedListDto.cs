using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs.Pagination
{
    public class PagedListDto<T>
    {
        [JsonPropertyOrder(1)]
        [JsonPropertyName("Dados")]
        public List<T> Items { get; set; } = new();

        [JsonPropertyOrder(2)]
        [JsonPropertyName("Pagina")]
        public int Page { get; set; }

        [JsonPropertyOrder(3)]
        [JsonPropertyName("Contagem Total")]
        public int TotalCount { get; set; }

        [JsonPropertyOrder(4)]
        [JsonPropertyName("Tamanho da pagina")]
        public int PageSize { get; set; }

        [JsonPropertyOrder(5)]
        [JsonPropertyName("Tem a proxima pagina")]
        public bool HasNext { get; set; }
    }
}
