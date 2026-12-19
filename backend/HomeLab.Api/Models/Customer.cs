namespace HomeLab.Api.Models;

/// <summary>One row of the customers table (the patient or family).</summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>One row of the sites table (a home address that belongs to a customer).</summary>
public class Site
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string Address { get; set; } = "";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
}
