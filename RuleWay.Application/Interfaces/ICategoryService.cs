using RuleWay.Application.Dtos;
using RuleWay.Domain.Entities;

namespace RuleWay.Application.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<Category> CreateAsync(CategoryDto dto);
}