using System.Collections.Generic;
namespace Client.Entities;


public class Supplier
{
    public int SupplierId { get; set; }
    public required string Name { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    
    public int? AddressId { get; set; }

    
    public Address? Address { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
}