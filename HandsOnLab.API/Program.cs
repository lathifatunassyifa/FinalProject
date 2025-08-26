using HandsOnLab.BL.Extensions;
using HandsOnLab.DAL; // Pastikan namespace ini sesuai
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ====== Registrasi BL (+ DAL + AutoMapper) ======
builder.Services.AddBusinessLayerServices();

// ====== Registrasi DbContext ======
builder.Services.AddDbContext<DealershipProjectContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBProjectConnectionString")));

// ====== MVC & Swagger ======
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "Dealership API",
//        Version = "v1",
//        Description = "API untuk DealershipProject (Car, Dealer, DealerCar, Guest, TestDrive)"
//    });
//});

var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dealership API v1");
//        c.RoutePrefix = string.Empty;
//    });
//}
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowLocalhost");

app.MapControllers();
app.Run();



