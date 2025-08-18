using Microsoft.AspNetCore.Mvc;
using ProvaPub.Application.DTOs.Order;
using ProvaPub.Domain.Interfaces.Time;
using Swashbuckle.AspNetCore.Annotations;
using ProvaPub.Domain.Interfaces.Services.OrderService;

namespace ProvaPub.Presentation.Controllers
{
    /// <summary>
    /// Esse teste simula um pagamento de uma compra.
    /// O método PayOrder aceita diversas formas de pagamento. Dentro desse método é feita uma estrutura de diversos "if" para cada um deles.
    /// Sabemos, no entanto, que esse formato não é adequado, em especial para futuras inclusões de formas de pagamento.
    /// Como você reestruturaria o método PayOrder para que ele ficasse mais aderente com as boas práticas de arquitetura de sistemas?
    /// 
    /// Outra parte importante é em relação à data (OrderDate) do objeto Order. Ela deve ser salva no banco como UTC mas deve retornar para o cliente no fuso horário do Brasil. 
    /// Demonstre como você faria isso.
    /// </summary>
    
    [ApiController]
    [Route("[controller]")]
    public class Parte3Controller : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILocalTimeService _localTimeService;

        public Parte3Controller(IOrderService orderService, ILocalTimeService localTimeService)
        {
            _orderService = orderService;
            _localTimeService = localTimeService;
        }

        /// <summary>
        /// Cria um pedido e processa pagamento.
        /// A data do pedido é salva em UTC no banco; aqui retornamos um DTO com a data convertida para o fuso brasileiro.
        /// </summary>
        [HttpPost("Orders")]
        [SwaggerOperation(Summary = "Cria um pedido e processa pagamento.")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<OrderDto>> PlaceOrder([FromBody] OrderRequestDto request)
        {
            var order = await _orderService.PayOrderAsync(request.PaymentMethod, request.PaymentValue, request.CustomerId);

            var dto = new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                Value = order.Value,
                OrderDate = _localTimeService.ConvertUtcToBrazilTime(order.OrderDate)
            };

            return Ok(dto);
        }
    }
}
