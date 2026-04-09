namespace WhatsUpLuxembourg.Modules.News;

public class NewsItem
{
    public string Title { get; set; } = "";
    public string Source { get; set; } = "";
    public string Url { get; set; } = "";
    public DateTime Published { get; set; }
    public string Category { get; set; } = "";
}
