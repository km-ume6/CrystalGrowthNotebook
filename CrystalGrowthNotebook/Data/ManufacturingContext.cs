using CrystalGrowthNotebook.Models;
using Microsoft.EntityFrameworkCore;

namespace CrystalGrowthNotebook.Data
{
    public class ManufacturingContext : DbContext
    {
        public ManufacturingContext(DbContextOptions<ManufacturingContext> options) : base(options)
        {
        }

        public DbSet<CGNote> CGNotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CGNote>()
                .HasIndex(x => new { x.MachineName, x.CrystalGrowthDate });
        }
    }
}
