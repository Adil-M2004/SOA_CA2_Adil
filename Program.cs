using Scalar.AspNetCore;
using SOA_CA2_Adil.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Cars")
    ?? "Data Source=Cars.db;Foreign Keys=True"; // New line 

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSqlite<CarContext>(connectionString);
builder.Services.AddScoped<ICarRepository, CarRepository>(); //New Line: Register the CarRepository as a scoped service for ICarRepository

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<CarContext>();
    await database.Database.MigrateAsync();
}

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