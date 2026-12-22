using Microsoft.AspNetCore.Mvc;
using MyProject.Application;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExternalProductsController : ControllerBase
    {
        private readonly DummyJsonProductService _productService;

        public ExternalProductsController(
            DummyJsonProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var products = await _productService.GetAllAsync();

                return Ok(products);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "External API is unavailable.");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var product = await _productService.GetByIdAsync(id);

                return product == null ? NotFound() : Ok(product);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "External API is unavailable.");
            }
        }
    }
}



