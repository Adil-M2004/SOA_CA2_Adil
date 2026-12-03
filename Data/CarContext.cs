using Microsoft.EntityFrameworkCore;
using SOA_CA2_Adil.Models;

namespace SOA_CA2_Adil.Data;

public class CarContext : DbContext
{
    public CarContext(DbContextOptions<CarContext> options)
        : base(options)
    {
    }

    public DbSet<Make> Makes { get; set; } = null!;
    public DbSet<CarModel> CarModels { get; set; } = null!;
    public DbSet<Listing> Listings { get; set; } = null!;

    // Keep your existing OnModelCreating method here.
}