using HotellerieYacin.Models.HotellerieModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HotellerieYacin.Migrations;

[DbContext(typeof(HotellerieDbContext))]
public class HotellerieDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.13")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        modelBuilder.Entity("HotellerieYacin.Models.HotellerieModel.Appreciation", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            b.Property<string>("Commentaire")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<int>("HotelId")
                .HasColumnType("int");

            b.Property<int>("Note")
                .HasColumnType("int");

            b.Property<string>("NomPers")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.HasKey("Id");

            b.HasIndex("HotelId");

            b.ToTable("Appreciations");
        });

        modelBuilder.Entity("HotellerieYacin.Models.HotellerieModel.Hotel", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            b.Property<int>("Etoiles")
                .HasColumnType("int");

            b.Property<string>("Nom")
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            b.Property<string>("Pays")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<string>("SiteWeb")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.Property<string>("Tel")
                .HasColumnType("nvarchar(max)");

            b.Property<string>("Ville")
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            b.HasKey("Id");

            b.ToTable("Hotels");
        });

        modelBuilder.Entity("HotellerieYacin.Models.HotellerieModel.Appreciation", b =>
        {
            b.HasOne("HotellerieYacin.Models.HotellerieModel.Hotel", "Hotel")
                .WithMany("Appreciations")
                .HasForeignKey("HotelId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Hotel");
        });

        modelBuilder.Entity("HotellerieYacin.Models.HotellerieModel.Hotel", b =>
        {
            b.Navigation("Appreciations");
        });
    }
}
