using System.Globalization;
using System.Web;

namespace WhatsUpLuxembourg.Modules.Events;

public class EventService
{
    private readonly List<LuxEvent> _events = new();
    private bool _loaded;

    public async Task<List<LuxEvent>> GetEventsAsync(int limit = 50)
    {
        await EnsureLoadedAsync();
        return _events.Take(limit).ToList();
    }

    public async Task<List<LuxEvent>> SearchEventsAsync(string query, int limit = 50)
    {
        await EnsureLoadedAsync();
        if (string.IsNullOrWhiteSpace(query))
            return _events.Take(limit).ToList();

        return _events
            .Where(e => e.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                     || e.Address.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(limit)
            .ToList();
    }

    public async Task<List<LuxEvent>> GetEventsByDateAsync(DateTime date, int limit = 50)
    {
        await EnsureLoadedAsync();
        return _events
            .Where(e => e.StartDate.Date == date.Date)
            .Take(limit)
            .ToList();
    }

    public async Task<int> GetTotalCountAsync()
    {
        await EnsureLoadedAsync();
        return _events.Count;
    }

    public async Task<(DateTime Min, DateTime Max)> GetDateRangeAsync()
    {
        await EnsureLoadedAsync();
        if (_events.Count == 0)
            return (DateTime.MinValue, DateTime.MinValue);
        return (_events.Min(e => e.StartDate), _events.Max(e => e.StartDate));
    }

    private async Task EnsureLoadedAsync()
    {
        if (_loaded) return;

        var filePath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "events.txt");
        if (!File.Exists(filePath))
        {
            // Try repo root
            filePath = Path.Combine(AppContext.BaseDirectory, "events.txt");
        }

        // Also try a common location
        var candidates = new[]
        {
            filePath,
            "/home/user/LuxembourgEvents/events.txt",
            "events.txt",
            Path.Combine(Directory.GetCurrentDirectory(), "events.txt"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "events.txt"),
        };

        string? resolvedPath = candidates.FirstOrDefault(File.Exists);
        if (resolvedPath == null)
        {
            _loaded = true;
            return;
        }

        var lines = await File.ReadAllLinesAsync(resolvedPath);

        // Skip header lines (first 2 lines: header + separator)
        foreach (var line in lines.Skip(2))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            try
            {
                var evt = ParseFixedWidthLine(line);
                if (evt != null)
                    _events.Add(evt);
            }
            catch
            {
                // Skip unparseable lines
            }
        }

        _loaded = true;
    }

    private static LuxEvent? ParseFixedWidthLine(string line)
    {
        // Fixed-width format: 160 chars address, 160 chars title, then date, lat, lng
        if (line.Length < 330) return null;

        var address = HttpUtility.HtmlDecode(line[..160].Trim());
        var title = HttpUtility.HtmlDecode(line[160..320].Trim());
        var remainder = line[320..].Trim();

        var parts = remainder.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3) return null;

        // Date is "YYYY-MM-DD HH:mm:ss.nnnnnnn" (2 parts)
        var dateStr = parts[0] + " " + parts[1];
        if (!DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate))
            return null;

        double.TryParse(parts[2], CultureInfo.InvariantCulture, out var lat);
        double.TryParse(parts.Length > 3 ? parts[3] : "0", CultureInfo.InvariantCulture, out var lng);

        return new LuxEvent
        {
            Title = title,
            Address = address,
            StartDate = startDate,
            Latitude = lat,
            Longitude = lng
        };
    }
}
