using Microsoft.EntityFrameworkCore;
using WeatherAppBackend.Data;
using WeatherAppBackend.Data.Cities.Create;
using WeatherAppBackend.Data.Cities.Delete;
using WeatherAppBackend.Data.Cities.GetAll;
using WeatherAppBackend.Data.Cities.GetSelected;
using WeatherAppBackend.Data.Cities.Select;
using WeatherAppBackend.Data.WeatherEntries.Create;
using WeatherAppBackend.Services.Cities.Create;
using WeatherAppBackend.Services.Cities.Delete;
using WeatherAppBackend.Services.Cities.GetAll;
using WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;
using WeatherAppBackend.Services.Cities.Select;
using WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;
using WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseInMemoryDatabase("WeatherDb"));

builder.Services.AddTransient<IGetCityCoordinatesByCityNameService, GetCityCoordinatesByCityNameService>();
builder.Services.AddTransient<ICityCreateService, CityCreateService>();
builder.Services.AddTransient<ICityCreateRepository, CityCreateRepository>();
builder.Services.AddTransient<ICityGetSelectedRepository, CityGetSelectedRepository>();
builder.Services.AddTransient<ICityGetAllService, CityGetAllService>();
builder.Services.AddTransient<ICityGetAllRepository, CityGetAllRepository>();
builder.Services.AddTransient<IWeatherEntryGetFromSelectedCityService, WeatherEntryGetFromSelectedCityService>();
builder.Services.AddTransient<IWeatherEntryGetFromApiByCityCoordinatesService, WeatherEntryGetFromApiByCityCoordinatesService>();
builder.Services.AddTransient<IWeatherEntryCreateRepository, WeatherEntryCreateRepository>();
builder.Services.AddTransient<ICitySelectService, CitySelectService>();
builder.Services.AddTransient<ICitySelectRepository, CitySelectRepository>();
builder.Services.AddTransient<ICityDeleteService, CityDeleteService>();
builder.Services.AddTransient<ICityDeleteRepository, CityDeleteRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.MapControllers();
app.UseHttpsRedirection();

app.Run();