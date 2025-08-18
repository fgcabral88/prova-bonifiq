using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProvaPub.Application.Converters
{
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        private const string Format = "dd-MM-yyyy";
        private static readonly IFormatProvider FormatProvider = CultureInfo.InvariantCulture;

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
                throw new JsonException($"Formato inválido para DateOnly. Esperado string com formato '{Format}'.");

            var s = reader.GetString();

            if (string.IsNullOrWhiteSpace(s))
                throw new JsonException($"Formato inválido para DateOnly. Esperado string com formato '{Format}'.");

            if (DateOnly.TryParseExact(s, Format, FormatProvider, DateTimeStyles.None, out var d))
                return d;

            if (DateOnly.TryParse(s, FormatProvider, DateTimeStyles.None, out d))
                return d;

            throw new JsonException($"Formato inválido para DateOnly. Esperado '{Format}'.");
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format, FormatProvider));
        }
    }
}
