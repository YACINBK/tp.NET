using Microsoft.EntityFrameworkCore;

namespace HotellerieYacin.Models.HotellerieModel;

public class HotellerieDbContext : DbContext
{
    public HotellerieDbContext(DbContextOptions<HotellerieDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hotel> Hotels { get; set; }

    public DbSet<Appreciation> Appreciations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appreciation>()
            .HasOne(a => a.Hotel)
            .WithMany(h => h.Appreciations)
            .HasForeignKey(a => a.HotelId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
