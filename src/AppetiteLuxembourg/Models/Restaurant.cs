using Luxembourg.Platform.Models;

namespace AppetiteLuxembourg.Models;

public class Restaurant
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Cuisine { get; set; } = "";
    public List<string> Tags { get; set; } = new();
    public Address Location { get; set; } = new();
    public string Phone { get; set; } = "";
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsOpen { get; set; } = true;
    public string OpenHours { get; set; } = "11:00-22:00";
    public int PrepTimeMinutes { get; set; } = 20;
    public decimal MinOrder { get; set; }
    public bool AcceptsPickup { get; set; } = true;
    public List<MenuCategory> Menu { get; set; } = new();
}

public class MenuCategory
{
    public string Name { get; set; } = "";
    public List<MenuItem> Items { get; set; } = new();
}

public class MenuItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..6];
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsPopular { get; set; }
    public bool IsVegetarian { get; set; }
    public bool IsVegan { get; set; }
    public bool IsSpicy { get; set; }
    public List<string> Allergens { get; set; } = new();
}

public class Order
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8].ToUpper();
    public string RestaurantId { get; set; } = "";
    public string RestaurantName { get; set; } = "";
    public string UserId { get; set; } = "";
    public List<OrderItem> Items { get; set; } = new();
    public decimal Subtotal => Items.Sum(i => i.Price * i.Quantity);
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadyAt { get; set; }
    public string? SpecialInstructions { get; set; }
}

public class OrderItem
{
    public string MenuItemId { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;
}

public enum OrderStatus
{
    Pending,
    Confirmed,
    Preparing,
    Ready,
    PickedUp,
    Cancelled
}
