namespace RuleWay.Application.Dtos;

public class ProductFilterDto
{
    public string? Keyword { get; set; }
    public int? MinStock { get; set; }
    public int? MaxStock { get; set; }
    
}