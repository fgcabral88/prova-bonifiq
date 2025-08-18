using System.Text.Json.Serialization;

namespace ProvaPub.Application.DTOs.Order
{
    public class OrderRequestDto
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal PaymentValue { get; set; }
        public int CustomerId { get; set; }
    }
}
