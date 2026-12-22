namespace Client.Entities;

public class Ingredient
{
    public int IngredientId { get; set; }
    public required string Name { get; set; }
    public string? ArticleNumber { get; set; }
    public decimal PricePerKg { get; set; }

    // Foreign key
    public int? SupplierId { get; set; }

    // Navigation property
    public Supplier? Supplier { get; set; }
}