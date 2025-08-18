using Microsoft.AspNetCore.Mvc;
using ProvaPub.Application.DTOs.Product;
using Swashbuckle.AspNetCore.Annotations;
using ProvaPub.Application.DTOs.Customer;
using ProvaPub.Application.DTOs.Pagination;
using ProvaPub.Domain.Interfaces.Services.Product;
using ProvaPub.Domain.Interfaces.Services.Customer;

namespace ProvaPub.Presentation.Controllers
{
    /// <summary>
    /// Precisamos fazer algumas alterações:
    /// 1 - Não importa qual page é informada, sempre são retornados os mesmos resultados. Faça a correção.
    /// 2 - Altere os códigos abaixo para evitar o uso de "new", como em "new ProductService()". Utilize a Injeção de Dependência para resolver esse problema
    /// 3 - Dê uma olhada nos arquivos /Models/CustomerList e /Models/ProductList. Veja que há uma estrutura que se repete. 
    /// Como você faria pra criar uma estrutura melhor, com menos repetição de código? E quanto ao CustomerService/ProductService. Você acha que seria possível evitar a repetição de código?
    /// 
    /// </summary>

    [ApiController]
    [Route("[controller]")]
    public class Parte2Controller : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;

        public Parte2Controller(IProductService productService, ICustomerService customerService)
        {
            _productService = productService;
            _customerService = customerService;
        }

        /// <summary>
        /// Retorna produtos paginados.
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        [HttpGet("Products")]
        [SwaggerOperation(Summary = "Endpoint que retorna todos os produtos paginados.")]
        [ProducesResponseType(typeof(PagedListDto<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public ActionResult<PagedListDto<ProductDto>> ListProducts(int page = 1)
        {
            if (page <= 0)
                page = 1;

            var result = _productService.ListProducts(page);

            return Ok(result);
        }

        /// <summary>
        /// Retorna clientes paginados.
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        [HttpGet("Customers")]
        [SwaggerOperation(Summary = "Endpoint que retorna todos os clientes paginados.")]
        [ProducesResponseType(typeof(PagedListDto<CustomerDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public ActionResult<PagedListDto<CustomerDto>> ListCustomers(int page = 1)
        {
            if (page <= 0)
                page = 1;

            var result = _customerService.ListCustomers(page);

            return Ok(result);
        }
    }
}
