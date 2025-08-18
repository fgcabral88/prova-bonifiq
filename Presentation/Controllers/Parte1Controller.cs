using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ProvaPub.Domain.Interfaces.Services;
using ProvaPub.Application.DTOs.RandomNumber;

namespace ProvaPub.Presentation.Controllers
{
    /// <summary>
    /// Ao rodar o código abaixo o serviço deveria sempre retornar um número diferente, mas ele fica retornando sempre o mesmo número.
    /// 1 - Faça as alterações para que o retorno seja sempre diferente
    /// 2 - Tome cuidado 
    /// </summary>
    
    [ApiController]
    [Route("[controller]")]
    public class Parte1Controller : ControllerBase
    {
        private readonly IRandomService _randomService;

        public Parte1Controller(IRandomService randomService)
        {
            _randomService = randomService;
        }

        /// <summary>
        /// Retorna números aleatórios.
        /// </summary>
        [HttpGet]
        [SwaggerOperation(Summary = "Endpoint gerador de numeros aleatorios.")]
        [ProducesResponseType(typeof(RandomNumberDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<ActionResult<RandomNumberDto>> Index()
        {
            var result = await _randomService.GetRandom();

            return Ok(result);
        }
    }
}
