using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using SchoolAPI.Models;

namespace SchoolAPI.Migrations;

[DbContext(typeof(SchoolDbContext))]
public class SchoolDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.13")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        modelBuilder.Entity("SchoolAPI.Models.School", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            b.Property<string>("City")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<string>("Director")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<string>("Name")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<double>("Rating")
                .HasColumnType("float");

            b.Property<string>("Sections")
                .HasColumnType("nvarchar(max)");

            b.Property<string>("WebSite")
                .HasColumnType("nvarchar(max)");

            b.HasKey("Id");

            b.ToTable("Schools");

            b.HasData(
                new
                {
                    Id = 1,
                    City = "Sousse",
                    Director = "Direction ENISo",
                    Name = "ENISo",
                    Rating = 4.6,
                    Sections = "IA, Génie industriel, Mécatronique",
                    WebSite = "https://www.eniso.rnu.tn"
                },
                new
                {
                    Id = 2,
                    City = "Tunis",
                    Director = "Direction ENIT",
                    Name = "ENIT",
                    Rating = 4.8,
                    Sections = "Informatique, Génie civil, Génie électrique",
                    WebSite = "https://enit.rnu.tn"
                },
                new
                {
                    Id = 3,
                    City = "Sfax",
                    Director = "Direction ENIS",
                    Name = "ENIS",
                    Rating = 4.3,
                    Sections = "Génie mécanique, Génie biologique, Informatique"
                });
        });
    }
}
