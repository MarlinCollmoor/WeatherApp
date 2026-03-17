using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data;
using WeatherAppBackend.Data.Cities.Create;
using WeatherAppBackend.Services.Cities.Create;
using WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseInMemoryDatabase("WeatherDb"));

builder.Services.AddTransient<IGetCityCoordinatesByCityNameService, GetCityCoordinatesByCityNameService>();
builder.Services.AddTransient<ICityCreateService, CityCreateService>();
builder.Services.AddTransient<ICityCreateRepository, CityCreateRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.MapControllers();
app.UseHttpsRedirection();

app.Run();