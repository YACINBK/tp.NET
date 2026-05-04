using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models;

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public DbSet<School> Schools { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<School>().HasData(
            new School
            {
                Id = 1,
                Name = "ENISo",
                Sections = "IA, Génie industriel, Mécatronique",
                City = "Sousse",
                Director = "Direction ENISo",
                Rating = 4.6,
                WebSite = "https://www.eniso.rnu.tn"
            },
            new School
            {
                Id = 2,
                Name = "ENIT",
                Sections = "Informatique, Génie civil, Génie électrique",
                City = "Tunis",
                Director = "Direction ENIT",
                Rating = 4.8,
                WebSite = "https://enit.rnu.tn"
            },
            new School
            {
                Id = 3,
                Name = "ENIS",
                Sections = "Génie mécanique, Génie biologique, Informatique",
                City = "Sfax",
                Director = "Direction ENIS",
                Rating = 4.3
            });
    }
}
