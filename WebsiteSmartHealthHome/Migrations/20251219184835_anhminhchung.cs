using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class anhminhchung : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "urlAnh",
                table: "CT_DichVu",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "urlAnh",
                table: "CT_DichVu");
        }
    }
}
