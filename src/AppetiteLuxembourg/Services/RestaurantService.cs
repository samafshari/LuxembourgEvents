using AppetiteLuxembourg.Models;
using Luxembourg.Platform.Models;

namespace AppetiteLuxembourg.Services;

public class RestaurantService
{
    private readonly List<Restaurant> _restaurants;

    public RestaurantService()
    {
        _restaurants = GenerateSampleRestaurants();
    }

    public Task<List<Restaurant>> GetAllAsync(string? cuisine = null)
    {
        var query = _restaurants.AsEnumerable();
        if (!string.IsNullOrEmpty(cuisine))
            query = query.Where(r => r.Cuisine.Equals(cuisine, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(query.OrderByDescending(r => r.Rating).ToList());
    }

    public Task<Restaurant?> GetByIdAsync(string id) =>
        Task.FromResult(_restaurants.FirstOrDefault(r => r.Id == id));

    public Task<List<Restaurant>> SearchAsync(string query) =>
        Task.FromResult(_restaurants
            .Where(r => r.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        r.Cuisine.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        r.Tags.Any(t => t.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .ToList());

    public Task<List<string>> GetCuisinesAsync() =>
        Task.FromResult(_restaurants.Select(r => r.Cuisine).Distinct().OrderBy(c => c).ToList());

    private static List<Restaurant> GenerateSampleRestaurants()
    {
        return new List<Restaurant>
        {
            new()
            {
                Id = "mosconi", Name = "Mosconi", Cuisine = "Italian", Description = "Michelin-starred Italian fine dining in the heart of Luxembourg City.",
                Rating = 4.8, ReviewCount = 342, PrepTimeMinutes = 25, MinOrder = 15,
                Location = new Address { Street = "Rue Münster", Number = "13", City = "Luxembourg City", PostalCode = "2160" },
                Tags = new() { "Fine Dining", "Michelin Star", "Pasta", "Wine" },
                Menu = new()
                {
                    new() { Name = "Antipasti", Items = new()
                    {
                        new() { Name = "Burrata e Pomodorini", Price = 18, Description = "Fresh burrata with cherry tomatoes and basil", IsVegetarian = true, IsPopular = true },
                        new() { Name = "Carpaccio di Manzo", Price = 22, Description = "Beef carpaccio with rocket and parmesan" },
                        new() { Name = "Vitello Tonnato", Price = 19, Description = "Veal with tuna sauce" },
                    }},
                    new() { Name = "Primi", Items = new()
                    {
                        new() { Name = "Tagliolini al Tartufo", Price = 32, Description = "Fresh pasta with black truffle", IsPopular = true },
                        new() { Name = "Risotto ai Funghi Porcini", Price = 28, Description = "Porcini mushroom risotto", IsVegetarian = true },
                        new() { Name = "Spaghetti alle Vongole", Price = 26, Description = "Spaghetti with clams" },
                    }},
                    new() { Name = "Secondi", Items = new()
                    {
                        new() { Name = "Branzino al Forno", Price = 38, Description = "Oven-baked sea bass with vegetables" },
                        new() { Name = "Filetto di Manzo", Price = 42, Description = "Beef fillet with red wine sauce", IsPopular = true },
                    }},
                }
            },
            new()
            {
                Id = "beet", Name = "Beet", Cuisine = "Healthy", Description = "Plant-forward restaurant with creative vegan and vegetarian dishes.",
                Rating = 4.6, ReviewCount = 189, PrepTimeMinutes = 15, MinOrder = 10,
                Location = new Address { Street = "Rue du Fossé", Number = "4", City = "Luxembourg City", PostalCode = "1536" },
                Tags = new() { "Vegan", "Healthy", "Bowls", "Smoothies" },
                Menu = new()
                {
                    new() { Name = "Bowls", Items = new()
                    {
                        new() { Name = "Buddha Bowl", Price = 14.50m, Description = "Quinoa, avocado, chickpeas, tahini", IsVegan = true, IsPopular = true },
                        new() { Name = "Poké Bowl", Price = 15.90m, Description = "Rice, salmon, edamame, mango" },
                        new() { Name = "Falafel Bowl", Price = 13.50m, Description = "Falafel, hummus, tabbouleh, pickled veg", IsVegan = true },
                    }},
                    new() { Name = "Smoothies", Items = new()
                    {
                        new() { Name = "Green Machine", Price = 6.50m, Description = "Spinach, banana, mango, ginger", IsVegan = true },
                        new() { Name = "Berry Blast", Price = 6.50m, Description = "Mixed berries, yogurt, granola", IsVegetarian = true },
                    }},
                }
            },
            new()
            {
                Id = "amsamosa", Name = "Am Samsoa", Cuisine = "Luxembourgish", Description = "Traditional Luxembourgish cuisine with a modern twist. Local ingredients.",
                Rating = 4.5, ReviewCount = 278, PrepTimeMinutes = 30, MinOrder = 12,
                Location = new Address { Street = "Rue de la Loge", Number = "7", City = "Luxembourg City", PostalCode = "1945" },
                Tags = new() { "Traditional", "Local", "Seasonal" },
                Menu = new()
                {
                    new() { Name = "Lëtzebuergesch", Items = new()
                    {
                        new() { Name = "Bouneschlupp", Price = 9.50m, Description = "Traditional green bean soup with potatoes and bacon", IsPopular = true },
                        new() { Name = "Judd mat Gaardebounen", Price = 22, Description = "Smoked pork collar with broad beans — national dish", IsPopular = true },
                        new() { Name = "Kniddelen", Price = 16, Description = "Luxembourgish flour dumplings with cream sauce", IsVegetarian = true },
                        new() { Name = "Friture de la Moselle", Price = 18, Description = "Fried fish from the Moselle river" },
                    }},
                    new() { Name = "Desserts", Items = new()
                    {
                        new() { Name = "Quetschentaart", Price = 7.50m, Description = "Traditional plum tart", IsVegetarian = true, IsPopular = true },
                        new() { Name = "Verwurelter", Price = 6, Description = "Fried dough pastry with sugar", IsVegetarian = true },
                    }},
                }
            },
            new()
            {
                Id = "yamayu", Name = "Yamayu Santatsu", Cuisine = "Japanese", Description = "Authentic Japanese restaurant. Fresh sushi, ramen, and izakaya dishes.",
                Rating = 4.7, ReviewCount = 421, PrepTimeMinutes = 20, MinOrder = 15,
                Location = new Address { Street = "Rue de Notre-Dame", Number = "26", City = "Luxembourg City", PostalCode = "2240" },
                Tags = new() { "Sushi", "Ramen", "Japanese", "Izakaya" },
                Menu = new()
                {
                    new() { Name = "Sushi & Sashimi", Items = new()
                    {
                        new() { Name = "Salmon Nigiri (6 pcs)", Price = 14, IsPopular = true },
                        new() { Name = "Tuna Sashimi (8 pcs)", Price = 18 },
                        new() { Name = "Dragon Roll (8 pcs)", Price = 16, Description = "Shrimp tempura, avocado, eel sauce", IsPopular = true },
                        new() { Name = "Vegetable Maki Set", Price = 12, IsVegetarian = true, IsVegan = true },
                    }},
                    new() { Name = "Hot Dishes", Items = new()
                    {
                        new() { Name = "Tonkotsu Ramen", Price = 16, Description = "Pork bone broth, chashu, egg, nori", IsPopular = true },
                        new() { Name = "Chicken Katsu Curry", Price = 15, Description = "Breaded chicken with Japanese curry rice" },
                        new() { Name = "Vegetable Tempura", Price = 13, IsVegetarian = true },
                    }},
                }
            },
            new()
            {
                Id = "wengegrapes", Name = "Wenge & Grapes", Cuisine = "French", Description = "French bistro with excellent wine selection. Seasonal menu.",
                Rating = 4.4, ReviewCount = 156, PrepTimeMinutes = 25, MinOrder = 12,
                Location = new Address { Street = "Rue Louvigny", Number = "15", City = "Luxembourg City", PostalCode = "1946" },
                Tags = new() { "French", "Bistro", "Wine", "Seasonal" },
                Menu = new()
                {
                    new() { Name = "Entrées", Items = new()
                    {
                        new() { Name = "Soupe à l'Oignon", Price = 9, Description = "Classic French onion soup with gruyère crouton", IsVegetarian = true },
                        new() { Name = "Salade de Chèvre Chaud", Price = 14, Description = "Warm goat cheese salad with honey", IsVegetarian = true, IsPopular = true },
                    }},
                    new() { Name = "Plats", Items = new()
                    {
                        new() { Name = "Steak Frites", Price = 24, Description = "Angus steak with hand-cut fries and béarnaise", IsPopular = true },
                        new() { Name = "Confit de Canard", Price = 22, Description = "Duck confit with sarladaise potatoes" },
                        new() { Name = "Moules Marinières", Price = 19, Description = "Mussels in white wine, served with fries" },
                    }},
                }
            },
            new()
            {
                Id = "cocottes", Name = "Cocottes", Cuisine = "Brunch", Description = "All-day brunch spot. Eggs, pancakes, and specialty coffee.",
                Rating = 4.3, ReviewCount = 523, PrepTimeMinutes = 15, MinOrder = 8,
                Location = new Address { Street = "Rue Chimay", Number = "2", City = "Luxembourg City", PostalCode = "1333" },
                Tags = new() { "Brunch", "Coffee", "Eggs", "Pancakes" },
                Menu = new()
                {
                    new() { Name = "Brunch", Items = new()
                    {
                        new() { Name = "Eggs Benedict", Price = 14, Description = "Poached eggs, hollandaise, English muffin", IsVegetarian = true, IsPopular = true },
                        new() { Name = "Avocado Toast", Price = 12, Description = "Sourdough, smashed avocado, poached egg, chili flakes", IsVegetarian = true, IsPopular = true },
                        new() { Name = "Fluffy Pancakes", Price = 11, Description = "Stack of 3 with maple syrup and berries", IsVegetarian = true },
                        new() { Name = "Full English", Price = 16, Description = "Eggs, bacon, sausage, beans, toast, mushrooms" },
                    }},
                    new() { Name = "Drinks", Items = new()
                    {
                        new() { Name = "Flat White", Price = 4.20m, IsVegetarian = true },
                        new() { Name = "Fresh Orange Juice", Price = 5, IsVegan = true },
                        new() { Name = "Matcha Latte", Price = 5.50m, IsVegetarian = true },
                    }},
                }
            },
            new()
            {
                Id = "namthai", Name = "Nam Thai", Cuisine = "Thai", Description = "Authentic Thai street food. Spicy curries, pad thai, and som tam.",
                Rating = 4.5, ReviewCount = 267, PrepTimeMinutes = 15, MinOrder = 10,
                Location = new Address { Street = "Rue des Capucins", Number = "30", City = "Luxembourg City", PostalCode = "1313" },
                Tags = new() { "Thai", "Street Food", "Spicy", "Curry" },
                Menu = new()
                {
                    new() { Name = "Starters", Items = new()
                    {
                        new() { Name = "Tom Yum Kung", Price = 8.50m, Description = "Spicy prawn soup with lemongrass", IsSpicy = true, IsPopular = true },
                        new() { Name = "Spring Rolls (4 pcs)", Price = 6, IsVegan = true },
                        new() { Name = "Som Tam", Price = 7, Description = "Green papaya salad", IsSpicy = true, IsVegan = true },
                    }},
                    new() { Name = "Mains", Items = new()
                    {
                        new() { Name = "Pad Thai", Price = 14, Description = "Rice noodles, shrimp, peanuts, lime", IsPopular = true },
                        new() { Name = "Green Curry", Price = 15, Description = "Chicken green curry with Thai basil", IsSpicy = true, IsPopular = true },
                        new() { Name = "Massaman Curry", Price = 15, Description = "Beef massaman with potatoes and peanuts" },
                        new() { Name = "Pad Kra Pao Tofu", Price = 13, Description = "Stir-fried tofu with holy basil", IsVegan = true, IsSpicy = true },
                    }},
                }
            },
            new()
            {
                Id = "pizza-hatch", Name = "Pizza Hatch", Cuisine = "Pizza", Description = "Neapolitan-style pizza with 48-hour dough. Wood-fired oven.",
                Rating = 4.6, ReviewCount = 389, PrepTimeMinutes = 15, MinOrder = 10,
                Location = new Address { Street = "Rue du Marché-aux-Herbes", Number = "18", City = "Luxembourg City", PostalCode = "1728" },
                Tags = new() { "Pizza", "Neapolitan", "Wood-Fired", "Italian" },
                Menu = new()
                {
                    new() { Name = "Pizze", Items = new()
                    {
                        new() { Name = "Margherita", Price = 12, Description = "San Marzano, fior di latte, basil", IsVegetarian = true, IsPopular = true },
                        new() { Name = "Diavola", Price = 14, Description = "Spicy salami, mozzarella", IsSpicy = true, IsPopular = true },
                        new() { Name = "Quattro Formaggi", Price = 15, Description = "Mozzarella, gorgonzola, parmesan, fontina", IsVegetarian = true },
                        new() { Name = "Prosciutto e Rucola", Price = 16, Description = "Parma ham, rocket, shaved parmesan" },
                        new() { Name = "Vegan Garden", Price = 14, Description = "Vegan cheese, grilled vegetables, olives", IsVegan = true },
                    }},
                }
            },
        };
    }
}
