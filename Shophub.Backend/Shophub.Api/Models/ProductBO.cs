namespace Shophub.Api.Models;

public class ProductBO
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public CategoryBO Category { get; set; } = new();
    public List<ProductImageBO> Images { get; set; } = new();
}

public class ProductImageBO
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ImageUrl { get; set; } = "";
}