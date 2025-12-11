using EcoTrade.Application.DTOs;
using EcoTrade.Application.Interfaces;
using EcoTrade.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoTrade.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMLPriceService _mlService;

        public ProductsController(IProductService productService, IMLPriceService mlService)
        {
            _productService = productService;
            _mlService = mlService;
        }

        [HttpPost("recommend-price")]
        [Authorize]
        public ActionResult<float> RecommendPrice([FromBody] RecommendPriceDto dto)
        {
            var predictedPrice = _mlService.PredictPrice(dto.Name, dto.Description ?? "");
            return Ok(predictedPrice);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductImageDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            byte[]? imageBytes = null;

            if (dto.ImageFile != null && dto.ImageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await dto.ImageFile.CopyToAsync(memoryStream);
                    imageBytes = memoryStream.ToArray();
                }
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ImageData = imageBytes,
                CreatedAt = DateTime.UtcNow
            };

            // Düzeltilen kısım:
            await _productService.AddProductAsync(product);

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = imageBytes != null
                    ? $"data:image/jpeg;base64,{Convert.ToBase64String(imageBytes)}"
                    : null
            };

            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, productDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult<ProductDto>> UpdateProduct(Guid id, [FromBody] UpdateProductDto updateProductDto)
        {
            var updatedProduct = await _productService.UpdateProductAsync(id, updateProductDto);
            if (updatedProduct == null) return NotFound();
            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var result = await _productService.DeleteProductAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}