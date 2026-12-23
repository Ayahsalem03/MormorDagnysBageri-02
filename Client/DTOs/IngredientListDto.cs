namespace Client.DTOs;

public class IngredientListDto
{
    public int IngredientId { get; set; }
    public required string Name { get; set; }
    public string? ArticleNumber { get; set; }
    public decimal PricePerKg { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
}