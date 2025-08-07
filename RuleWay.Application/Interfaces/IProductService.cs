using RuleWay.Application.Dtos;
using RuleWay.Domain.Entities;

namespace RuleWay.Application.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> CreateAsync(ProductDto dto);
    Task<Product?> UpdateAsync(int id, ProductDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<Product>> FilterAsync(ProductFilterDto filter);
}