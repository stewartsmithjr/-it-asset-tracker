using Microsoft.EntityFrameworkCore;

namespace ItAssetTracker.Api.Models
{
    public class ItAssetTrackerContext : DbContext
    {
        public ItAssetTrackerContext(DbContextOptions<ItAssetTrackerContext> options)
       : base(options)
        {
        }

        public DbSet<ItAssetTracker.Api.Models.Asset> Assets { get; set; } = default!;
        public DbSet<ItAssetTracker.Api.Models.Ticket> Tickets { get; set; } = default!;

        public DbSet<ItAssetTracker.Api.Models.Employee> Employees { get; set; } = default!;

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Ticket>().HasOne(t => t.assignedTo).WithMany().OnDelete(DeleteBehavior.Restrict);
            
            base.OnModelCreating(modelBuilder);
        }

    }
}
