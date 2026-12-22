using System.Collections.Generic;

namespace Client.Entities;

public class Address
{
    public int AddressId { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
    public required string City { get; set; }

    // Navigation property
    public List<Supplier> Suppliers { get; set; } = [];
}