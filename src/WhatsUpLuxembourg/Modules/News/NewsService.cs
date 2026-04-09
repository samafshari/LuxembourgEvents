using System.Xml.Linq;

namespace WhatsUpLuxembourg.Modules.News;

public class NewsService
{
    private readonly HttpClient _http;

    // Luxembourg news RSS feeds
    private static readonly (string Name, string Url)[] RssFeeds = new[]
    {
        ("RTL.lu", "https://www.rtl.lu/rss.xml"),
        ("Tageblatt", "https://www.tageblatt.lu/feed/"),
        ("Chronicle.lu", "https://chronicle.lu/feed"),
        ("Delano", "https://delano.lu/feed"),
        ("Luxembourg Times", "https://www.luxtimes.lu/rss"),
    };

    public NewsService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<List<NewsItem>> GetLatestNewsAsync(int limit = 20)
    {
        var allItems = new List<NewsItem>();

        foreach (var (name, url) in RssFeeds)
        {
            try
            {
                var xml = await _http.GetStringAsync(url);
                var doc = XDocument.Parse(xml);
                var items = doc.Descendants("item").Take(5).Select(item => new NewsItem
                {
                    Title = item.Element("title")?.Value ?? "",
                    Source = name,
                    Url = item.Element("link")?.Value ?? "",
                    Published = DateTime.TryParse(item.Element("pubDate")?.Value, out var d) ? d : DateTime.Now,
                    Category = item.Element("category")?.Value ?? "General"
                });
                allItems.AddRange(items);
            }
            catch
            {
                // Skip unavailable feeds
            }
        }

        if (allItems.Count == 0)
            allItems = GetSampleNews();

        return allItems
            .OrderByDescending(n => n.Published)
            .Take(limit)
            .ToList();
    }

    private static List<NewsItem> GetSampleNews()
    {
        var now = DateTime.Now;
        return new List<NewsItem>
        {
            new() { Title = "Luxembourg GDP growth exceeds EU average in Q1", Source = "RTL.lu", Published = now.AddHours(-1), Category = "Economy" },
            new() { Title = "New tram extension to Findel airport approved", Source = "Tageblatt", Published = now.AddHours(-2), Category = "Transport" },
            new() { Title = "Schueberfouer preparations begin at Glacis", Source = "Chronicle.lu", Published = now.AddHours(-3), Category = "Events" },
            new() { Title = "Luxembourg ranked #1 for cross-border workers in EU", Source = "Delano", Published = now.AddHours(-4), Category = "Work" },
            new() { Title = "New cycling infrastructure connects Kirchberg to centre", Source = "Luxembourg Times", Published = now.AddHours(-5), Category = "Transport" },
            new() { Title = "Philharmonie announces 2025-2026 season programme", Source = "RTL.lu", Published = now.AddHours(-6), Category = "Culture" },
            new() { Title = "Housing prices stabilize in Luxembourg City", Source = "Tageblatt", Published = now.AddHours(-7), Category = "Housing" },
            new() { Title = "Record number of tourists visit Luxembourg in summer", Source = "Chronicle.lu", Published = now.AddHours(-8), Category = "Tourism" },
            new() { Title = "Free public transport usage continues to grow", Source = "Delano", Published = now.AddHours(-10), Category = "Transport" },
            new() { Title = "Luxembourg startups raise €500M in funding this year", Source = "Luxembourg Times", Published = now.AddHours(-12), Category = "Tech" },
            new() { Title = "Mudam opens major new contemporary art exhibition", Source = "RTL.lu", Published = now.AddHours(-14), Category = "Culture" },
            new() { Title = "Cross-border telework agreements extended with Belgium", Source = "Tageblatt", Published = now.AddHours(-16), Category = "Work" },
        };
    }
}
