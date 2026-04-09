namespace WhatsUpLuxembourg.Modules.Pharmacies;

public class Pharmacy
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string City { get; set; } = "";
    public string Phone { get; set; } = "";
    public bool OnDuty { get; set; }
    public DateTime DutyStart { get; set; }
    public DateTime DutyEnd { get; set; }
}
