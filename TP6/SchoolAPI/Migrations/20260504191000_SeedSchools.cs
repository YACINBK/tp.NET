using Microsoft.EntityFrameworkCore.Migrations;

namespace SchoolAPI.Migrations;

public partial class SeedSchools : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Schools",
            columns: new[] { "Id", "City", "Director", "Name", "Rating", "Sections", "WebSite" },
            values: new object[,]
            {
                { 1, "Sousse", "Direction ENISo", "ENISo", 4.6, "IA, Génie industriel, Mécatronique", "https://www.eniso.rnu.tn" },
                { 2, "Tunis", "Direction ENIT", "ENIT", 4.8, "Informatique, Génie civil, Génie électrique", "https://enit.rnu.tn" },
                { 3, "Sfax", "Direction ENIS", "ENIS", 4.3, "Génie mécanique, Génie biologique, Informatique", null }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Schools",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Schools",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Schools",
            keyColumn: "Id",
            keyValue: 3);
    }
}
