using Microsoft.AspNetCore.Mvc;
using RuleWay.Application.Dtos;
using RuleWay.Application.Interfaces;
using RuleWay.Domain.Entities;

namespace RuleWay.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _categoryService.GetAllAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest("Kategori adı boş olamaz.");
            }

            var result = await _categoryService.CreateAsync(dto);
            return Ok(result);
        }
    }
}