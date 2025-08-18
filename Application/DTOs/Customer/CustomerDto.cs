using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs.Customer
{
    public class CustomerDto : BaseDto
    {
        [JsonPropertyName("Nome")]
        public string Name { get; set; } = string.Empty;
    }
}
