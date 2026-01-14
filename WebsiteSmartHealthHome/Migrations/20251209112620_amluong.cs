using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class amluong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AmLuong",
                table: "CT_ThietBi",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmLuong",
                table: "CT_ThietBi");
        }
    }
}
