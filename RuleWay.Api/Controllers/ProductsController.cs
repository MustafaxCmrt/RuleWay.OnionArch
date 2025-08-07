using Microsoft.AspNetCore.Mvc;
using RuleWay.Application.Dtos;
using RuleWay.Application.Interfaces;

namespace RuleWay.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _productService.GetAllAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Post(ProductDto p)
        {
            if (p.Title == null || p.Title.Length > 200)
            {
                return BadRequest("title boş ya da uzun");
            }

            var result = await _productService.CreateAsync(p);
            if (result == null)
                return BadRequest("kategori yok");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto dto)
        {
            if (dto.Title == null || dto.Title.Length > 200)
            {
                return BadRequest("Geçersiz başlık");
            }

            var updated = await _productService.UpdateAsync(id, dto);
            if (updated == null)
                return BadRequest("kategori yok veya ürün bulunamadı");

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);
            if (!result)
                return NotFound("ürün yok");

            return Ok("Ürün silindi");
        }

        [HttpPost("filter")]
        public async Task<IActionResult> Filtre(ProductFilterDto f)
        {
            var sonuc = await _productService.FilterAsync(f);
            return Ok(sonuc);
        }
    }
}