namespace WhatsUpLuxembourg.Modules.Holidays;

public class PublicHoliday
{
    public string Name { get; set; } = "";
    public string NameFr { get; set; } = "";
    public string NameDe { get; set; } = "";
    public DateTime Date { get; set; }
    public bool IsToday => Date.Date == DateTime.Today;
    public bool IsPast => Date.Date < DateTime.Today;
    public int DaysUntil => (Date.Date - DateTime.Today).Days;
}

public class SchoolHoliday
{
    public string Name { get; set; } = "";
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public bool IsActive => DateTime.Today >= Start.Date && DateTime.Today <= End.Date;
}
