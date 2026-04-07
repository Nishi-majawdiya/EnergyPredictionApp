
using EnergyPredictionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EnergyPredictionApp.Data
{
    public class AppDbContext : DbContext
    {
        // Table
        public DbSet<EnergyRecord> EnergyData { get; set; }
        public DbSet<User> Users { get; set; }

        // Constructor
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Optional (for customization)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EnergyRecord>().ToTable("EnergyData");
        }
    }
}