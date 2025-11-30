using Microsoft.AspNetCore.Mvc;
using StoreApi.DTO;
using StoreApi.Services;

namespace StoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        protected ProductService _service = new ProductService();

        [HttpGet]
        [Route("AllProduct")]
        public IActionResult GetAllProductDTO() 
        {
            return Ok(_service.GetAllProducts());
        }

        [HttpGet]
        [Route("getById{id}")]
        public IActionResult GetProductByIdDTO(int id)
        {
            return Ok(_service.GetProductById(id));
        }

        [HttpPost]
        public IActionResult AddProductDto([FromBody] ProductDto product)
        {
            return Ok(_service.AddProductDto(product));
        }

        [HttpDelete]
        public IActionResult deleteProductDto(int id)
        {
            return Ok(_service.deleteProductDto(id));
        }

        [HttpPut]
        public IActionResult updateProductdto(ProductDto productDto ,int id)
        {
            return Ok(_service.updateProductdto(productDto,id));
        }

        [HttpGet]
        [Route("ChangeIsDelete")]
        public IActionResult changeIsDeleted(int id)
        {

            return Ok(_service.changeIsDeleted(id));
        }
    }
}
