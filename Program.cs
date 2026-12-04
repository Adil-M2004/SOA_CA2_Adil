using Scalar.AspNetCore;
using SOA_CA2_Adil.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Cars")
    ?? "Data Source=Cars.db;Foreign Keys=True"; // New line 

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSqlite<CarContext>(connectionString);
builder.Services.AddScoped<ICarRepository, CarRepository>(); //New Line: Register the CarRepository as a scoped service for ICarRepository

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // New line: Enable serving static files from the wwwroot folder
app.UseAuthorization();

app.MapControllers();

app.Run();