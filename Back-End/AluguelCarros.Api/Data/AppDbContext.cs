using Microsoft.EntityFrameworkCore;
using AluguelCarros.Api.Models;

namespace AluguelCarros.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Car> Cars { get; set; } = null!;
        public DbSet<Rental> Rentals { get; set; } = null!;
    }
}
