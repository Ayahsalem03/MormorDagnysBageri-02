namespace Client.DTOs;

public class CreateIngredientDto
{
    public required string Name { get; set; }
    public string? ArticleNumber { get; set; }
    public decimal PricePerKg { get; set; }
    public required int SupplierId { get; set; }
}