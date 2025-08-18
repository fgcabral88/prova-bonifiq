using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs
{
    public class BaseDto
    {
        [JsonPropertyName("Id")]
        public int Id { get; set; }
    }
}
