namespace WhatsUpLuxembourg.Modules.Weather;

public class WeatherData
{
    public double Temperature { get; set; }
    public double FeelsLike { get; set; }
    public double Humidity { get; set; }
    public double WindSpeed { get; set; }
    public string WindDirection { get; set; } = "";
    public string Condition { get; set; } = "";
    public string Icon { get; set; } = "";
    public double Pressure { get; set; }
    public double Visibility { get; set; }
    public DateTime Sunrise { get; set; }
    public DateTime Sunset { get; set; }
    public List<ForecastDay> Forecast { get; set; } = new();
}

public class ForecastDay
{
    public DateTime Date { get; set; }
    public double TempHigh { get; set; }
    public double TempLow { get; set; }
    public string Condition { get; set; } = "";
    public string Icon { get; set; } = "";
    public int PrecipChance { get; set; }
}
