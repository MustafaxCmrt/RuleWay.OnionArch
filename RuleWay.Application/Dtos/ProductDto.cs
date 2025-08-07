namespace RuleWay.Application.Dtos;

public class ProductDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public int Stock { get; set; }
    public int? CategoryId { get; set; }
}