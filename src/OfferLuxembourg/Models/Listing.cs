using Luxembourg.Platform.Models;

namespace OfferLuxembourg.Models;

public class Listing
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public PriceType PriceType { get; set; } = PriceType.Fixed;
    public string Currency { get; set; } = "EUR";
    public ListingCategory Category { get; set; }
    public string SubCategory { get; set; } = "";
    public Address Location { get; set; } = new();
    public List<string> ImageUrls { get; set; } = new();
    public ListingCondition Condition { get; set; } = ListingCondition.Good;
    public DateTime PostedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public string SellerUserId { get; set; } = "";
    public string SellerName { get; set; } = "";
    public int ViewCount { get; set; }
    public int MessageCount { get; set; }

    // Real estate specific
    public int? SurfaceM2 { get; set; }
    public int? Bedrooms { get; set; }
    public int? Bathrooms { get; set; }
    public bool? Furnished { get; set; }

    // Vehicle specific
    public int? Year { get; set; }
    public int? Mileage { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
}

public enum ListingCategory
{
    RealEstate,
    Cars,
    Electronics,
    Furniture,
    Fashion,
    Sports,
    HomeGarden,
    Services,
    Other
}

public enum PriceType
{
    Fixed,
    Negotiable,
    Free,
    OnRequest,
    PerMonth // for rentals
}

public enum ListingCondition
{
    New,
    LikeNew,
    Good,
    Fair,
    ForParts
}
