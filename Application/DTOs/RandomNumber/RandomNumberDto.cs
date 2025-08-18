using ProvaPub.Application.Converters;
using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs.RandomNumber
{
    public class RandomNumberDto
    {
        [JsonPropertyName("Numero")]
        public int Number { get; set; }

        [JsonPropertyName ("Gerado em")]
        [JsonConverter(typeof(DateOnlyJsonConverter))]
        public DateOnly GeneratedAt { get; set; }

        public RandomNumberDto() { }

        public RandomNumberDto(int number, DateOnly generatedAt)
        {
            Number = number;
            GeneratedAt = generatedAt;
        }
    }
}
