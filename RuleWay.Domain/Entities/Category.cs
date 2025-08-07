namespace RuleWay.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int MinStock { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
    
}