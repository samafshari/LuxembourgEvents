using WhatsUpLuxembourg.Modules.Events;
using WhatsUpLuxembourg.Modules.Transport;
using WhatsUpLuxembourg.Modules.Weather;
using WhatsUpLuxembourg.Modules.AirQuality;
using WhatsUpLuxembourg.Modules.FuelPrices;
using WhatsUpLuxembourg.Modules.Parking;
using WhatsUpLuxembourg.Modules.BikeSharing;
using WhatsUpLuxembourg.Modules.Pharmacies;
using WhatsUpLuxembourg.Modules.RiverLevels;
using WhatsUpLuxembourg.Modules.News;
using WhatsUpLuxembourg.Modules.Currency;
using WhatsUpLuxembourg.Modules.Holidays;
using WhatsUpLuxembourg.Components;
using Luxembourg.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient();
builder.Services.AddLuxembourgAuth();

// Register module services
builder.Services.AddSingleton<EventService>();
builder.Services.AddScoped<TransportService>();
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<AirQualityService>();
builder.Services.AddScoped<FuelPricesService>();
builder.Services.AddScoped<ParkingService>();
builder.Services.AddScoped<BikeSharingService>();
builder.Services.AddScoped<PharmaciesService>();
builder.Services.AddScoped<RiverLevelsService>();
builder.Services.AddScoped<NewsService>();
builder.Services.AddScoped<CurrencyService>();
builder.Services.AddSingleton<HolidaysService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
