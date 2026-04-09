namespace WhatsUpLuxembourg.Modules.FuelPrices;

public class FuelPrice
{
    public string FuelType { get; set; } = "";
    public double Price { get; set; }
    public string Unit { get; set; } = "EUR/L";
    public double Change { get; set; }
    public DateTime EffectiveDate { get; set; }
}

public class FuelStation
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public Dictionary<string, double> Prices { get; set; } = new();
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
