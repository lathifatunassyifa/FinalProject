var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession();

// Ambil base URL dari config
var apiBaseUrl = builder.Configuration["ApiBaseUrl"];
if (string.IsNullOrEmpty(apiBaseUrl))
{
    throw new InvalidOperationException("⚠️ ApiBaseUrl is not configured in appsettings.json");
}

// HttpClient services
builder.Services.AddHttpClient<ICarService, CarService>(c =>
    c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<IGuestService, GuestService>(c =>
    c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<ITestDriveService, TestDriveService>(c =>
    c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<IDealerService, DealerService>(c =>
    c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient<IDealerCarService, DealerCarService>(c =>
    c.BaseAddress = new Uri(apiBaseUrl));

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.MapDefaultControllerRoute();

app.Run();
