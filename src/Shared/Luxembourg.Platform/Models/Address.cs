namespace Luxembourg.Platform.Models;

public class Address
{
    public string Street { get; set; } = "";
    public string? Number { get; set; }
    public string City { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "Luxembourg";
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public string FullAddress =>
        string.IsNullOrEmpty(Number)
            ? $"{Street}, {PostalCode} {City}"
            : $"{Number} {Street}, {PostalCode} {City}";
}
