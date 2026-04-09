using Luxembourg.Platform.Models;
using OfferLuxembourg.Models;

namespace OfferLuxembourg.Services;

public class ListingService
{
    private readonly List<Listing> _listings;

    public ListingService()
    {
        _listings = GenerateSampleListings();
    }

    public Task<List<Listing>> GetAllAsync(ListingCategory? category = null, int page = 1, int pageSize = 20)
    {
        var query = _listings.Where(l => l.IsActive);
        if (category.HasValue)
            query = query.Where(l => l.Category == category.Value);

        return Task.FromResult(query
            .OrderByDescending(l => l.IsFeatured)
            .ThenByDescending(l => l.PostedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList());
    }

    public Task<Listing?> GetByIdAsync(string id) =>
        Task.FromResult(_listings.FirstOrDefault(l => l.Id == id));

    public Task<List<Listing>> SearchAsync(string query)
    {
        return Task.FromResult(_listings
            .Where(l => l.IsActive &&
                (l.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 l.Description.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(l => l.PostedAt)
            .ToList());
    }

    public Task<Dictionary<ListingCategory, int>> GetCategoryCountsAsync() =>
        Task.FromResult(_listings.Where(l => l.IsActive).GroupBy(l => l.Category).ToDictionary(g => g.Key, g => g.Count()));

    public Task<int> GetCountAsync() => Task.FromResult(_listings.Count(l => l.IsActive));

    private static List<Listing> GenerateSampleListings()
    {
        return new List<Listing>
        {
            // Real Estate
            new() { Title = "2BR Apartment — Kirchberg", Category = ListingCategory.RealEstate, SubCategory = "Rent", Price = 1850, PriceType = PriceType.PerMonth,
                Description = "Bright 2-bedroom apartment near Auchan Kirchberg. 75m², balcony, underground parking.",
                Location = new Address { City = "Kirchberg", PostalCode = "2540" }, SurfaceM2 = 75, Bedrooms = 2, Bathrooms = 1, Furnished = false,
                SellerName = "LuxImmo SA", PostedAt = DateTime.UtcNow.AddHours(-3), ViewCount = 234, IsFeatured = true },

            new() { Title = "Studio to rent — Gare area", Category = ListingCategory.RealEstate, SubCategory = "Rent", Price = 1200, PriceType = PriceType.PerMonth,
                Description = "Cozy studio, 35m², recently renovated. 5 min walk to Gare Centrale.",
                Location = new Address { City = "Luxembourg City", PostalCode = "1616" }, SurfaceM2 = 35, Bedrooms = 0, Bathrooms = 1,
                SellerName = "Marie L.", PostedAt = DateTime.UtcNow.AddHours(-6), ViewCount = 567 },

            new() { Title = "House for sale — Walferdange", Category = ListingCategory.RealEstate, SubCategory = "Sale", Price = 1250000, PriceType = PriceType.Negotiable,
                Description = "Detached 4BR house with garden, 180m² living space. Quiet residential area near school.",
                Location = new Address { City = "Walferdange", PostalCode = "7220" }, SurfaceM2 = 180, Bedrooms = 4, Bathrooms = 2,
                SellerName = "Engel & Völkers Lux", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 892, IsFeatured = true },

            // Cars
            new() { Title = "Tesla Model 3 Long Range 2022", Category = ListingCategory.Cars, Price = 38500, PriceType = PriceType.Negotiable,
                Description = "White, 25,000 km, autopilot, winter tires included. Luxembourg plates.",
                Location = new Address { City = "Strassen", PostalCode = "8010" }, Year = 2022, Mileage = 25000, FuelType = "Electric", Transmission = "Automatic",
                SellerName = "Thomas K.", PostedAt = DateTime.UtcNow.AddHours(-8), ViewCount = 345 },

            new() { Title = "VW Golf 8 GTI 2023", Category = ListingCategory.Cars, Price = 35900,
                Description = "DSG, 15,000 km, full options, dealer maintained. CT valid until 2025.",
                Location = new Address { City = "Bertrange", PostalCode = "8050" }, Year = 2023, Mileage = 15000, FuelType = "Petrol", Transmission = "Automatic",
                SellerName = "AutoCenter Bertrange", PostedAt = DateTime.UtcNow.AddDays(-2), ViewCount = 267, IsFeatured = true },

            new() { Title = "Peugeot 208 2019 — Great first car", Category = ListingCategory.Cars, Price = 12900,
                Description = "1.2 PureTech, 55,000 km, manual, AC, cruise control. Perfect for city driving.",
                Location = new Address { City = "Esch-sur-Alzette", PostalCode = "4002" }, Year = 2019, Mileage = 55000, FuelType = "Petrol", Transmission = "Manual",
                SellerName = "Ana S.", PostedAt = DateTime.UtcNow.AddDays(-3), ViewCount = 189 },

            // Electronics
            new() { Title = "MacBook Pro M3 14\" — Like New", Category = ListingCategory.Electronics, Price = 1650, Condition = ListingCondition.LikeNew,
                Description = "Space Black, 18GB RAM, 512GB SSD. AppleCare until 2026. Original box.",
                Location = new Address { City = "Luxembourg City", PostalCode = "1150" },
                SellerName = "David M.", PostedAt = DateTime.UtcNow.AddHours(-12), ViewCount = 156 },

            new() { Title = "PS5 + 2 Controllers + 5 Games", Category = ListingCategory.Electronics, Price = 380,
                Description = "Disc edition, perfect condition. Games: Spider-Man 2, FC25, GOW Ragnarok, Hogwarts, Returnal.",
                Location = new Address { City = "Differdange", PostalCode = "4501" }, Condition = ListingCondition.Good,
                SellerName = "Lucas B.", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 312 },

            // Furniture
            new() { Title = "IKEA MALM Double Bed + Mattress", Category = ListingCategory.Furniture, Price = 120, PriceType = PriceType.Negotiable,
                Description = "160x200cm, white, with HOVAG mattress. Good condition, must collect.",
                Location = new Address { City = "Bonnevoie", PostalCode = "1221" }, Condition = ListingCondition.Good,
                SellerName = "Sophie R.", PostedAt = DateTime.UtcNow.AddDays(-2), ViewCount = 89 },

            new() { Title = "Standing Desk — FlexiSpot E7", Category = ListingCategory.Furniture, Price = 280,
                Description = "Electric sit-stand desk, 140x70cm bamboo top. Barely used, selling due to move.",
                Location = new Address { City = "Limpertsberg", PostalCode = "1350" }, Condition = ListingCondition.LikeNew,
                SellerName = "Mark W.", PostedAt = DateTime.UtcNow.AddHours(-5), ViewCount = 134 },

            // Services
            new() { Title = "Portuguese/French Tutor — All levels", Category = ListingCategory.Services, Price = 40, PriceType = PriceType.Fixed,
                Description = "Native speaker, 5 years teaching experience. Online or in-person. €40/hour.",
                Location = new Address { City = "Luxembourg City", PostalCode = "1111" },
                SellerName = "Joana P.", PostedAt = DateTime.UtcNow.AddDays(-4), ViewCount = 67 },

            new() { Title = "Moving help — Man with van", Category = ListingCategory.Services, Price = 50, PriceType = PriceType.Fixed,
                Description = "Experienced mover. Small moves, IKEA pickup, furniture delivery. €50/hour all inclusive.",
                Location = new Address { City = "Luxembourg", PostalCode = "1111" },
                SellerName = "Pedro M.", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 445 },

            // Fashion
            new() { Title = "Canada Goose Parka — Size M", Category = ListingCategory.Fashion, Price = 450, Condition = ListingCondition.Good,
                Description = "Authentic, worn 2 winters. Perfect for Luxembourg winters. Receipt available.",
                Location = new Address { City = "Merl", PostalCode = "2145" },
                SellerName = "Emma D.", PostedAt = DateTime.UtcNow.AddDays(-5), ViewCount = 78 },

            // Free stuff
            new() { Title = "Moving out — Free books (50+)", Category = ListingCategory.Other, Price = 0, PriceType = PriceType.Free,
                Description = "English and French novels, cookbooks, travel guides. Must take all. Pickup in Gasperich.",
                Location = new Address { City = "Gasperich", PostalCode = "1617" },
                SellerName = "Alex T.", PostedAt = DateTime.UtcNow.AddHours(-2), ViewCount = 234 },

            // Sports
            new() { Title = "Canyon Endurace CF 7 — Road Bike", Category = ListingCategory.Sports, Price = 1800, PriceType = PriceType.Negotiable,
                Description = "Size M, Shimano 105, carbon frame. 3,000 km. Perfect for Lëtzebuerg cycling.",
                Location = new Address { City = "Mondorf-les-Bains", PostalCode = "5610" }, Condition = ListingCondition.Good,
                SellerName = "Nicolas F.", PostedAt = DateTime.UtcNow.AddDays(-3), ViewCount = 198 },
        };
    }
}
