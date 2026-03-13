using Microsoft.EntityFrameworkCore;
using webAPI_Practis.Data;
using webAPI_Practis.Data.Repos;
using webAPI_Practis.Data.Repos.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Lägg till controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Hämta connection string från appsettings.json
var connString = builder.Configuration.GetConnectionString("DefaultConnectionString");

// Konfigurera DbContext
builder.Services.AddDbContext<PersonContext>(options =>
    options.UseSqlServer(connString));

// Dependency Injection för repository
builder.Services.AddScoped<IPersonRepo, PersonRepo>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();