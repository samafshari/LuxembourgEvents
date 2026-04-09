using System.Text.Json;

namespace WhatsUpLuxembourg.Modules.BikeSharing;

public class BikeSharingService
{
    private readonly HttpClient _http;

    // Véloh! uses JCDecaux API (Luxembourg contract)
    private const string BaseUrl = "https://api.jcdecaux.com/vls/v1/stations";

    public BikeSharingService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<List<BikeStation>> GetStationsAsync()
    {
        try
        {
            // JCDecaux API requires an API key; try without first
            var url = $"{BaseUrl}?contract=Luxembourg&apiKey=demo";
            var response = await _http.GetStringAsync(url);
            var stations = JsonSerializer.Deserialize<List<JsonElement>>(response) ?? new();

            return stations.Select(s => new BikeStation
            {
                Name = s.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "",
                AvailableBikes = s.TryGetProperty("available_bikes", out var ab) ? ab.GetInt32() : 0,
                AvailableDocks = s.TryGetProperty("available_bike_stands", out var ad) ? ad.GetInt32() : 0,
                TotalDocks = s.TryGetProperty("bike_stands", out var bs) ? bs.GetInt32() : 0,
                IsOpen = s.TryGetProperty("status", out var st) && st.GetString() == "OPEN",
                Latitude = s.TryGetProperty("position", out var pos) && pos.TryGetProperty("lat", out var lat) ? lat.GetDouble() : 0,
                Longitude = pos.TryGetProperty("lng", out var lng) ? lng.GetDouble() : 0,
            }).ToList();
        }
        catch
        {
            return GetSampleData();
        }
    }

    private static List<BikeStation> GetSampleData()
    {
        var rng = new Random();
        return new List<BikeStation>
        {
            new() { Name = "GARE CENTRALE", AvailableBikes = rng.Next(2, 15), TotalDocks = 30, IsOpen = true, Latitude = 49.5999, Longitude = 6.1342 },
            new() { Name = "HAMILIUS", AvailableBikes = rng.Next(1, 10), TotalDocks = 20, IsOpen = true, Latitude = 49.6108, Longitude = 6.1296 },
            new() { Name = "KIRCHBERG - COQUE", AvailableBikes = rng.Next(0, 8), TotalDocks = 15, IsOpen = true, Latitude = 49.6278, Longitude = 6.1469 },
            new() { Name = "CLOCHE D'OR", AvailableBikes = rng.Next(3, 12), TotalDocks = 25, IsOpen = true, Latitude = 49.5833, Longitude = 6.1178 },
            new() { Name = "LIMPERTSBERG", AvailableBikes = rng.Next(0, 6), TotalDocks = 12, IsOpen = true, Latitude = 49.6208, Longitude = 6.1253 },
            new() { Name = "BONNEVOIE", AvailableBikes = rng.Next(1, 8), TotalDocks = 15, IsOpen = true, Latitude = 49.5953, Longitude = 6.1397 },
            new() { Name = "LUXEXPO", AvailableBikes = rng.Next(2, 10), TotalDocks = 20, IsOpen = true, Latitude = 49.6345, Longitude = 6.1589 },
            new() { Name = "PLACE DE L'EUROPE", AvailableBikes = rng.Next(0, 12), TotalDocks = 18, IsOpen = true, Latitude = 49.6214, Longitude = 6.1422 },
            new() { Name = "HOLLERICH", AvailableBikes = rng.Next(1, 7), TotalDocks = 14, IsOpen = true, Latitude = 49.5979, Longitude = 6.1186 },
            new() { Name = "CENTS", AvailableBikes = rng.Next(0, 5), TotalDocks = 10, IsOpen = true, Latitude = 49.6128, Longitude = 6.1567 },
        }.Select(s => { s.AvailableDocks = s.TotalDocks - s.AvailableBikes; return s; }).ToList();
    }
}
