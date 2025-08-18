using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs.Product
{
    public class ProductDto : BaseDto
    {
        [JsonPropertyName("Nome")]
        public string Name { get; set; } = string.Empty;
    }
}
