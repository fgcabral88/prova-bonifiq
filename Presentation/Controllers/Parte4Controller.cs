using Microsoft.AspNetCore.Mvc;
using ProvaPub.Domain.Interfaces;
using ProvaPub.Application.Services;
using ProvaPub.Infrastructure.Repository;
using Swashbuckle.AspNetCore.Annotations;

namespace ProvaPub.Presentation.Controllers
{
    /// <summary>
    /// O Código abaixo faz uma chmada para a regra de negócio que valida se um consumidor pode fazer uma compra.
    /// Crie o teste unitário para esse Service. Se necessário, faça as alterações no código para que seja possível realizar os testes.
    /// Tente criar a maior cobertura possível nos testes.
    /// 
    /// Utilize o framework de testes que desejar. 
    /// Crie o teste na pasta "Tests" da solution
    /// </summary>
   
    [ApiController]
    [Route("[controller]")]
    public class Parte4Controller : ControllerBase
    {
        private readonly TestDbContext _ctx;
        private readonly IDateTimeProvider _clock;

        public Parte4Controller(TestDbContext ctx, IDateTimeProvider clock)
        {
            _ctx = ctx;
            _clock = clock;
        }

        /// <summary>
        /// Endpoint que retornar se o cliente pode comprar.
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="purchaseValue"></param>
        /// <returns></returns>
        [HttpGet("CanPurchase")]
        [SwaggerOperation(Summary = "Endpoint que valida se um consumidor pode fazer uma compra")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<bool> CanPurchase(int customerId, decimal purchaseValue)
        {
            var result = new CustomerService(_ctx, _clock);

            return await result.CanPurchase(customerId, purchaseValue);
        }
    }
}
