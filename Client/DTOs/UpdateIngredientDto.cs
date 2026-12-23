namespace Client.DTOs;

public class UpdateIngredientDto
{
    public int IngredientId { get; set; }
    public decimal PricePerKg { get; set; }
    public int? SupplierId { get; set; }
}