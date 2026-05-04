using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using RestoManagerYacin.Models.RestosModel;

namespace RestoManagerYacin.Migrations;

[DbContext(typeof(RestosDbContext))]
public class RestosDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.13")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Avis", b =>
        {
            b.Property<int>("CodeAvis")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            b.Property<string>("Commentaire")
                .HasMaxLength(256)
                .HasColumnType("nvarchar(256)");

            b.Property<int>("Note")
                .HasColumnType("int");

            b.Property<string>("NomPersonne")
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnType("nvarchar(30)");

            b.Property<int>("NumResto")
                .HasColumnType("int");

            b.HasKey("CodeAvis");

            b.HasIndex("NumResto");

            b.ToTable("TAvis", "admin");
        });

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Proprietaire", b =>
        {
            b.Property<int>("Numero")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)")
                .HasColumnName("EmailProp");

            b.Property<string>("Gsm")
                .IsRequired()
                .HasMaxLength(8)
                .HasColumnType("nvarchar(8)")
                .HasColumnName("GsmProp");

            b.Property<string>("Nom")
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("NomProp");

            b.HasKey("Numero");

            b.ToTable("TProprietaire", "resto");
        });

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Restaurant", b =>
        {
            b.Property<int>("CodeResto")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn);

            b.Property<string>("NomResto")
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)");

            b.Property<int>("NumProp")
                .HasColumnType("int");

            b.Property<string>("Specialite")
                .IsRequired()
                .ValueGeneratedOnAdd()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)")
                .HasDefaultValue("Tunisienne")
                .HasColumnName("SpecResto");

            b.Property<string>("Tel")
                .IsRequired()
                .HasMaxLength(8)
                .HasColumnType("nvarchar(8)")
                .HasColumnName("TelResto");

            b.Property<string>("Ville")
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("nvarchar(20)")
                .HasColumnName("VilleResto");

            b.HasKey("CodeResto");

            b.HasIndex("NumProp");

            b.ToTable("TRestaurant", "resto");
        });

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Avis", b =>
        {
            b.HasOne("RestoManagerYacin.Models.RestosModel.Restaurant", "LeResto")
                .WithMany("LesAvis")
                .HasForeignKey("NumResto")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired()
                .HasConstraintName("Relation_Resto_Avis");

            b.Navigation("LeResto");
        });

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Restaurant", b =>
        {
            b.HasOne("RestoManagerYacin.Models.RestosModel.Proprietaire", "LeProprio")
                .WithMany("LesRestos")
                .HasForeignKey("NumProp")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired()
                .HasConstraintName("Relation_Proprio_Restos");

            b.Navigation("LeProprio");
        });

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Proprietaire", b =>
        {
            b.Navigation("LesRestos");
        });

        modelBuilder.Entity("RestoManagerYacin.Models.RestosModel.Restaurant", b =>
        {
            b.Navigation("LesAvis");
        });
    }
}
