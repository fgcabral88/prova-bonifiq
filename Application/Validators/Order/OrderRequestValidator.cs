using FluentValidation;
using ProvaPub.Application.DTOs.Order;
using ProvaPub.Domain.Interfaces.Processor.Payments;

namespace ProvaPub.Application.Validators.Order
{
    public class OrderRequestValidator : AbstractValidator<OrderRequestDto>
    {
        public OrderRequestValidator(IEnumerable<IPaymentProcessor> processors)
        {
            RuleFor(x => x.PaymentMethod)
                .NotEmpty()
                .WithMessage("paymentMethod é obrigatório.")
                .Must(method => processors != null && processors.Any(p => p.CanHandle(method)))
                .WithMessage("Forma de pagamento não suportada.");

            RuleFor(x => x.PaymentValue)
                .GreaterThan(0)
                .WithMessage("paymentValue deve ser maior que zero.");

            RuleFor(x => x.CustomerId)
                .GreaterThan(0)
                .WithMessage("customerId deve ser maior que zero.");
        }
    }
}
