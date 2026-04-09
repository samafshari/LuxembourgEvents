using System.Text.Json;

namespace WhatsUpLuxembourg.Modules.Weather;

public class WeatherService
{
    private readonly HttpClient _http;

    // Open-Meteo API — free, no API key required
    private const string BaseUrl = "https://api.open-meteo.com/v1/forecast";
    private const double LuxLat = 49.6117;
    private const double LuxLon = 6.1300;

    public WeatherService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<WeatherData> GetCurrentWeatherAsync()
    {
        try
        {
            var url = $"{BaseUrl}?latitude={LuxLat}&longitude={LuxLon}" +
                      "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m,wind_direction_10m,surface_pressure" +
                      "&daily=temperature_2m_max,temperature_2m_min,weather_code,precipitation_probability_max,sunrise,sunset" +
                      "&timezone=Europe/Luxembourg&forecast_days=7";

            var response = await _http.GetStringAsync(url);
            var doc = JsonDocument.Parse(response);
            var current = doc.RootElement.GetProperty("current");

            var weather = new WeatherData
            {
                Temperature = current.GetProperty("temperature_2m").GetDouble(),
                FeelsLike = current.GetProperty("apparent_temperature").GetDouble(),
                Humidity = current.GetProperty("relative_humidity_2m").GetDouble(),
                WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
                WindDirection = DegreesToDirection(current.GetProperty("wind_direction_10m").GetDouble()),
                Condition = WeatherCodeToCondition(current.GetProperty("weather_code").GetInt32()),
                Icon = WeatherCodeToIcon(current.GetProperty("weather_code").GetInt32()),
                Pressure = current.GetProperty("surface_pressure").GetDouble(),
            };

            if (doc.RootElement.TryGetProperty("daily", out var daily))
            {
                var dates = daily.GetProperty("time").EnumerateArray().ToList();
                var highs = daily.GetProperty("temperature_2m_max").EnumerateArray().ToList();
                var lows = daily.GetProperty("temperature_2m_min").EnumerateArray().ToList();
                var codes = daily.GetProperty("weather_code").EnumerateArray().ToList();
                var precip = daily.GetProperty("precipitation_probability_max").EnumerateArray().ToList();
                var sunrises = daily.GetProperty("sunrise").EnumerateArray().ToList();
                var sunsets = daily.GetProperty("sunset").EnumerateArray().ToList();

                if (sunrises.Count > 0)
                    weather.Sunrise = DateTime.Parse(sunrises[0].GetString()!);
                if (sunsets.Count > 0)
                    weather.Sunset = DateTime.Parse(sunsets[0].GetString()!);

                for (int i = 0; i < dates.Count; i++)
                {
                    weather.Forecast.Add(new ForecastDay
                    {
                        Date = DateTime.Parse(dates[i].GetString()!),
                        TempHigh = highs[i].GetDouble(),
                        TempLow = lows[i].GetDouble(),
                        Condition = WeatherCodeToCondition(codes[i].GetInt32()),
                        Icon = WeatherCodeToIcon(codes[i].GetInt32()),
                        PrecipChance = precip[i].GetInt32()
                    });
                }
            }

            return weather;
        }
        catch
        {
            return GetSampleWeather();
        }
    }

    private static string DegreesToDirection(double deg) => deg switch
    {
        >= 337.5 or < 22.5 => "N",
        >= 22.5 and < 67.5 => "NE",
        >= 67.5 and < 112.5 => "E",
        >= 112.5 and < 157.5 => "SE",
        >= 157.5 and < 202.5 => "S",
        >= 202.5 and < 247.5 => "SW",
        >= 247.5 and < 292.5 => "W",
        _ => "NW"
    };

    private static string WeatherCodeToCondition(int code) => code switch
    {
        0 => "Clear sky",
        1 => "Mainly clear",
        2 => "Partly cloudy",
        3 => "Overcast",
        45 or 48 => "Fog",
        51 or 53 or 55 => "Drizzle",
        61 or 63 or 65 => "Rain",
        66 or 67 => "Freezing rain",
        71 or 73 or 75 => "Snow",
        77 => "Snow grains",
        80 or 81 or 82 => "Rain showers",
        85 or 86 => "Snow showers",
        95 => "Thunderstorm",
        96 or 99 => "Thunderstorm + hail",
        _ => "Unknown"
    };

    private static string WeatherCodeToIcon(int code) => code switch
    {
        0 => "☀️",
        1 => "🌤️",
        2 => "⛅",
        3 => "☁️",
        45 or 48 => "🌫️",
        51 or 53 or 55 => "🌦️",
        61 or 63 or 65 => "🌧️",
        66 or 67 => "🌧️",
        71 or 73 or 75 or 77 => "❄️",
        80 or 81 or 82 => "🌧️",
        85 or 86 => "🌨️",
        95 or 96 or 99 => "⛈️",
        _ => "🌡️"
    };

    private static WeatherData GetSampleWeather() => new()
    {
        Temperature = 14.5,
        FeelsLike = 12.8,
        Humidity = 72,
        WindSpeed = 15.3,
        WindDirection = "SW",
        Condition = "Partly cloudy",
        Icon = "⛅",
        Pressure = 1013.2,
        Sunrise = DateTime.Today.AddHours(6).AddMinutes(45),
        Sunset = DateTime.Today.AddHours(20).AddMinutes(30),
        Forecast = Enumerable.Range(0, 7).Select(i => new ForecastDay
        {
            Date = DateTime.Today.AddDays(i),
            TempHigh = 14 + i % 3,
            TempLow = 6 + i % 2,
            Condition = i % 3 == 0 ? "Rain" : "Partly cloudy",
            Icon = i % 3 == 0 ? "🌧️" : "⛅",
            PrecipChance = 20 + i * 10
        }).ToList()
    };
}
