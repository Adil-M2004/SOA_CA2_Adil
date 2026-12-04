using Scalar.AspNetCore;
using SOA_CA2_Adil.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Cars")
    ?? "Data Source=Cars.db;Foreign Keys=True";

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSqlite<CarContext>(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();