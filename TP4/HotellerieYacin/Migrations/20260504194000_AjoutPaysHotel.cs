using Microsoft.EntityFrameworkCore.Migrations;

namespace HotellerieYacin.Migrations;

public partial class AjoutPaysHotel : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Pays",
            table: "Hotels",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "Tunisie");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Pays",
            table: "Hotels");
    }
}
