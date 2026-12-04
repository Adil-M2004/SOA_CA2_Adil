using SOA_CA2_Adil.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//new line: Get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("Cars")
    ?? "Data Source=Cars.db;Foreign Keys=True";

builder.Services.AddDbContext<CarContext>(options => options.UseSqlite(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//NEW LINE: Add the CarContext to the DI container
builder.Services.AddSqlite<CarContext>(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
