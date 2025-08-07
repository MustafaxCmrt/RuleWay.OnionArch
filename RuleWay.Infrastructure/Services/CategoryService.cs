using Microsoft.EntityFrameworkCore;
using RuleWay.Application.Dtos;
using RuleWay.Application.Interfaces;
using RuleWay.Domain.Entities;
using RuleWay.Infrastructure.Data;

namespace RuleWay.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> CreateAsync(CategoryDto dto)
        {
            var cat = new Category
            {
                Name = dto.Name,
                MinStock = dto.MinStock
            };

            _context.Categories.Add(cat);
            await _context.SaveChangesAsync();

            return cat;
        }
    }
}