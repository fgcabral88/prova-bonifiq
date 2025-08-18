using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs.Order
{
    public class OrderDto : BaseDto
    {
        [JsonPropertyName("Cliente")]
        public int CustomerId { get; set; }

        [JsonPropertyName("Valor")]
        public decimal Value { get; set; }

        [JsonPropertyName("Data")]
        public DateTime OrderDate { get; set; }
    }
}
