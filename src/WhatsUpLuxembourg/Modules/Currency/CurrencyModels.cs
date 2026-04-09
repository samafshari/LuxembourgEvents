namespace WhatsUpLuxembourg.Modules.Currency;

public class ExchangeRate
{
    public string Currency { get; set; } = "";
    public string Code { get; set; } = "";
    public double Rate { get; set; }
    public double Change { get; set; }
    public double ChangePercent { get; set; }
}
