using Microsoft.EntityFrameworkCore;
using RuleWay.Application.Dtos;
using RuleWay.Application.Interfaces;
using RuleWay.Domain.Entities;
using RuleWay.Infrastructure.Data;

namespace RuleWay.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product?> CreateAsync(ProductDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == dto.CategoryId);

            if (category == null) return null;

            var product = new Product
            {
                Title = dto.Title,
                Description = dto.Description,
                StockAmount = dto.Stock,
                CategoryId = dto.CategoryId,
                IsPublished = dto.Stock >= category.MinStock
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<Product?> UpdateAsync(int id, ProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return null;

            var category = await _context.Categories.FindAsync(dto.CategoryId);
            if (category == null) return null;

            product.Title = dto.Title;
            product.Description = dto.Description;
            product.StockAmount = dto.Stock;
            product.CategoryId = dto.CategoryId;
            product.IsPublished = dto.Stock >= category.MinStock;

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Product>> FilterAsync(ProductFilterDto filter)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Keyword))
            {
                query = query.Where(p =>
                    p.Title.Contains(filter.Keyword) ||
                    (p.Description != null && p.Description.Contains(filter.Keyword)) ||
                    (p.Category != null && p.Category.Name.Contains(filter.Keyword))
                );
            }

            if (filter.MinStock.HasValue)
                query = query.Where(p => p.StockAmount >= filter.MinStock.Value);

            if (filter.MaxStock.HasValue)
                query = query.Where(p => p.StockAmount <= filter.MaxStock.Value);

            return await query.ToListAsync();
        }
    }
}