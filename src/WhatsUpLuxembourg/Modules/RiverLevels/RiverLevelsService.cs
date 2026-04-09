namespace WhatsUpLuxembourg.Modules.RiverLevels;

public class RiverLevelsService
{
    private readonly HttpClient _http;

    // data.public.lu has hydrology data
    // inondations.lu provides flood monitoring

    public RiverLevelsService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public Task<List<RiverStation>> GetRiverLevelsAsync()
    {
        // Luxembourg's main rivers and monitoring stations
        // In production, fetch from inondations.lu or data.public.lu hydrology datasets
        var rng = new Random();

        var stations = new List<RiverStation>
        {
            new() { River = "Alzette", Station = "Hesperange", Level = 85 + rng.Next(-10, 15), NormalLevel = 80, FloodLevel = 200, AlertLevel = "normal", Trend = rng.Next(-2, 3), LastUpdate = DateTime.Now },
            new() { River = "Alzette", Station = "Mersch", Level = 72 + rng.Next(-8, 12), NormalLevel = 70, FloodLevel = 180, AlertLevel = "normal", Trend = rng.Next(-1, 2), LastUpdate = DateTime.Now },
            new() { River = "Alzette", Station = "Ettelbruck", Level = 95 + rng.Next(-5, 20), NormalLevel = 90, FloodLevel = 220, AlertLevel = "normal", Trend = rng.Next(-3, 4), LastUpdate = DateTime.Now },
            new() { River = "Pétrusse", Station = "Luxembourg", Level = 35 + rng.Next(-5, 10), NormalLevel = 30, FloodLevel = 100, AlertLevel = "normal", Trend = rng.Next(-1, 2), LastUpdate = DateTime.Now },
            new() { River = "Moselle", Station = "Remich", Level = 220 + rng.Next(-20, 30), NormalLevel = 200, FloodLevel = 500, AlertLevel = "normal", Trend = rng.Next(-5, 5), LastUpdate = DateTime.Now },
            new() { River = "Moselle", Station = "Grevenmacher", Level = 210 + rng.Next(-15, 25), NormalLevel = 195, FloodLevel = 480, AlertLevel = "normal", Trend = rng.Next(-4, 4), LastUpdate = DateTime.Now },
            new() { River = "Sûre", Station = "Diekirch", Level = 110 + rng.Next(-10, 20), NormalLevel = 100, FloodLevel = 250, AlertLevel = "normal", Trend = rng.Next(-2, 3), LastUpdate = DateTime.Now },
            new() { River = "Sûre", Station = "Wasserbillig", Level = 180 + rng.Next(-15, 25), NormalLevel = 170, FloodLevel = 400, AlertLevel = "normal", Trend = rng.Next(-3, 5), LastUpdate = DateTime.Now },
            new() { River = "Our", Station = "Vianden", Level = 65 + rng.Next(-8, 12), NormalLevel = 60, FloodLevel = 160, AlertLevel = "normal", Trend = rng.Next(-2, 3), LastUpdate = DateTime.Now },
            new() { River = "Attert", Station = "Colmar-Berg", Level = 55 + rng.Next(-5, 10), NormalLevel = 50, FloodLevel = 130, AlertLevel = "normal", Trend = rng.Next(-1, 2), LastUpdate = DateTime.Now },
        };

        // Set alert levels based on thresholds
        foreach (var s in stations)
        {
            var ratio = s.Level / s.FloodLevel;
            s.AlertLevel = ratio switch
            {
                > 0.8 => "danger",
                > 0.6 => "warning",
                > 0.45 => "watch",
                _ => "normal"
            };
        }

        return Task.FromResult(stations);
    }
}
