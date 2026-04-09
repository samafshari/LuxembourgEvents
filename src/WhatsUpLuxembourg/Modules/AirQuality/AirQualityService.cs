using System.Text.Json;

namespace WhatsUpLuxembourg.Modules.AirQuality;

public class AirQualityService
{
    private readonly HttpClient _http;

    // Open-Meteo Air Quality API — free, no key
    private const string BaseUrl = "https://air-quality-api.open-meteo.com/v1/air-quality";
    private const double LuxLat = 49.6117;
    private const double LuxLon = 6.1300;

    public AirQualityService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<AirQualityData> GetCurrentAsync()
    {
        try
        {
            var url = $"{BaseUrl}?latitude={LuxLat}&longitude={LuxLon}" +
                      "&current=european_aqi,pm10,pm2_5,nitrogen_dioxide,ozone,sulphur_dioxide" +
                      "&timezone=Europe/Luxembourg";

            var response = await _http.GetStringAsync(url);
            var doc = JsonDocument.Parse(response);
            var current = doc.RootElement.GetProperty("current");

            var aqi = current.GetProperty("european_aqi").GetInt32();

            return new AirQualityData
            {
                Aqi = aqi,
                Level = AqiToLevel(aqi),
                Color = AqiToColor(aqi),
                Timestamp = DateTime.Now,
                Station = "Luxembourg City",
                Pollutants = new List<Pollutant>
                {
                    new() { Name = "PM2.5", Code = "pm25", Value = current.GetProperty("pm2_5").GetDouble(), Unit = "µg/m³", Limit = 25 },
                    new() { Name = "PM10", Code = "pm10", Value = current.GetProperty("pm10").GetDouble(), Unit = "µg/m³", Limit = 50 },
                    new() { Name = "NO₂", Code = "no2", Value = current.GetProperty("nitrogen_dioxide").GetDouble(), Unit = "µg/m³", Limit = 200 },
                    new() { Name = "O₃", Code = "o3", Value = current.GetProperty("ozone").GetDouble(), Unit = "µg/m³", Limit = 180 },
                    new() { Name = "SO₂", Code = "so2", Value = current.GetProperty("sulphur_dioxide").GetDouble(), Unit = "µg/m³", Limit = 350 },
                }
            };
        }
        catch
        {
            return GetSampleData();
        }
    }

    private static string AqiToLevel(int aqi) => aqi switch
    {
        <= 20 => "Good",
        <= 40 => "Fair",
        <= 60 => "Moderate",
        <= 80 => "Poor",
        <= 100 => "Very Poor",
        _ => "Hazardous"
    };

    private static string AqiToColor(int aqi) => aqi switch
    {
        <= 20 => "var(--accent-green)",
        <= 40 => "var(--accent-green)",
        <= 60 => "var(--accent-amber)",
        <= 80 => "var(--accent-amber)",
        <= 100 => "var(--accent-red)",
        _ => "var(--accent-red)"
    };

    private static AirQualityData GetSampleData() => new()
    {
        Aqi = 32,
        Level = "Fair",
        Color = "var(--accent-green)",
        Timestamp = DateTime.Now,
        Station = "Luxembourg City",
        Pollutants = new()
        {
            new() { Name = "PM2.5", Code = "pm25", Value = 8.2, Unit = "µg/m³", Limit = 25 },
            new() { Name = "PM10", Code = "pm10", Value = 15.4, Unit = "µg/m³", Limit = 50 },
            new() { Name = "NO₂", Code = "no2", Value = 22.1, Unit = "µg/m³", Limit = 200 },
            new() { Name = "O₃", Code = "o3", Value = 65.3, Unit = "µg/m³", Limit = 180 },
            new() { Name = "SO₂", Code = "so2", Value = 3.1, Unit = "µg/m³", Limit = 350 },
        }
    };
}
