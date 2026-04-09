namespace WhatsUpLuxembourg.Modules.Holidays;

public class HolidaysService
{
    public List<PublicHoliday> GetPublicHolidays(int year)
    {
        // Luxembourg has 11 official public holidays
        var easter = CalculateEaster(year);

        return new List<PublicHoliday>
        {
            new() { Name = "New Year's Day", NameFr = "Jour de l'An", NameDe = "Neujahr", Date = new DateTime(year, 1, 1) },
            new() { Name = "Easter Monday", NameFr = "Lundi de Pâques", NameDe = "Ostermontag", Date = easter.AddDays(1) },
            new() { Name = "Labour Day", NameFr = "Fête du Travail", NameDe = "Tag der Arbeit", Date = new DateTime(year, 5, 1) },
            new() { Name = "Europe Day", NameFr = "Journée de l'Europe", NameDe = "Europatag", Date = new DateTime(year, 5, 9) },
            new() { Name = "Ascension Day", NameFr = "Ascension", NameDe = "Christi Himmelfahrt", Date = easter.AddDays(39) },
            new() { Name = "Whit Monday", NameFr = "Lundi de Pentecôte", NameDe = "Pfingstmontag", Date = easter.AddDays(50) },
            new() { Name = "National Day", NameFr = "Fête nationale", NameDe = "Nationalfeiertag", Date = new DateTime(year, 6, 23) },
            new() { Name = "Assumption Day", NameFr = "Assomption", NameDe = "Mariä Himmelfahrt", Date = new DateTime(year, 8, 15) },
            new() { Name = "All Saints' Day", NameFr = "Toussaint", NameDe = "Allerheiligen", Date = new DateTime(year, 11, 1) },
            new() { Name = "Christmas Day", NameFr = "Noël", NameDe = "Weihnachten", Date = new DateTime(year, 12, 25) },
            new() { Name = "St. Stephen's Day", NameFr = "Saint-Étienne", NameDe = "Stephanstag", Date = new DateTime(year, 12, 26) },
        };
    }

    public List<SchoolHoliday> GetSchoolHolidays(int year)
    {
        // Approximate Luxembourg school holidays
        return new List<SchoolHoliday>
        {
            new() { Name = "Carnival", Start = new DateTime(year, 2, 22), End = new DateTime(year, 3, 2) },
            new() { Name = "Easter", Start = new DateTime(year, 4, 12), End = new DateTime(year, 4, 27) },
            new() { Name = "Whitsun", Start = new DateTime(year, 5, 24), End = new DateTime(year, 6, 1) },
            new() { Name = "Summer", Start = new DateTime(year, 7, 15), End = new DateTime(year, 9, 14) },
            new() { Name = "All Saints", Start = new DateTime(year, 10, 26), End = new DateTime(year, 11, 3) },
            new() { Name = "Christmas", Start = new DateTime(year, 12, 20), End = new DateTime(year + 1, 1, 5) },
        };
    }

    public PublicHoliday? GetNextHoliday()
    {
        var today = DateTime.Today;
        var holidays = GetPublicHolidays(today.Year);
        var next = holidays.FirstOrDefault(h => h.Date.Date >= today);

        if (next == null)
        {
            holidays = GetPublicHolidays(today.Year + 1);
            next = holidays.FirstOrDefault(h => h.Date.Date >= today);
        }

        return next;
    }

    private static DateTime CalculateEaster(int year)
    {
        // Anonymous Gregorian algorithm
        int a = year % 19;
        int b = year / 100;
        int c = year % 100;
        int d = b / 4;
        int e = b % 4;
        int f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4;
        int k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * m + 114) / 31;
        int day = ((h + l - 7 * m + 114) % 31) + 1;
        return new DateTime(year, month, day);
    }
}
