namespace WhatsUpLuxembourg.Modules.Pharmacies;

public class PharmaciesService
{
    private readonly HttpClient _http;

    // pharmacie.lu provides duty pharmacy info
    // data.public.lu also has pharmacy datasets

    public PharmaciesService(IHttpClientFactory httpClientFactory)
    {
        _http = httpClientFactory.CreateClient();
        _http.Timeout = TimeSpan.FromSeconds(10);
    }

    public Task<List<Pharmacy>> GetOnDutyPharmaciesAsync()
    {
        // In production, scrape from pharmacie.lu or use data.public.lu API
        // Pharmacies de garde rotate on a schedule
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var pharmacies = new List<Pharmacy>
        {
            new() { Name = "Pharmacie de la Gare", Address = "38, Avenue de la Gare", City = "Luxembourg", Phone = "4710-77", OnDuty = true, DutyStart = today, DutyEnd = tomorrow },
            new() { Name = "Pharmacie du Glacis", Address = "12, Avenue de la Faïencerie", City = "Luxembourg", Phone = "22 29 36", OnDuty = true, DutyStart = today, DutyEnd = tomorrow },
            new() { Name = "Pharmacie Bonnevoie", Address = "74, Route de Thionville", City = "Luxembourg", Phone = "48 80 18", OnDuty = true, DutyStart = today, DutyEnd = tomorrow },
            new() { Name = "Pharmacie Esch-Centre", Address = "15, Rue de l'Alzette", City = "Esch-sur-Alzette", Phone = "54 11 55", OnDuty = true, DutyStart = today, DutyEnd = tomorrow },
            new() { Name = "Pharmacie de Differdange", Address = "62, Grand-Rue", City = "Differdange", Phone = "58 82 82", OnDuty = true, DutyStart = today, DutyEnd = tomorrow },
            new() { Name = "Pharmacie de Dudelange", Address = "88, Avenue Grande-Duchesse Charlotte", City = "Dudelange", Phone = "51 05 51", OnDuty = false, DutyStart = tomorrow, DutyEnd = tomorrow.AddDays(1) },
            new() { Name = "Pharmacie Ettelbruck", Address = "5, Grand-Rue", City = "Ettelbruck", Phone = "81 22 33", OnDuty = true, DutyStart = today, DutyEnd = tomorrow },
            new() { Name = "Pharmacie Diekirch", Address = "20, Avenue de la Gare", City = "Diekirch", Phone = "80 33 44", OnDuty = false, DutyStart = tomorrow, DutyEnd = tomorrow.AddDays(1) },
        };

        return Task.FromResult(pharmacies);
    }
}
