using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class tamnhinvagia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "Gia",
                table: "CanHo",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "GiaThue",
                table: "CanHo",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TamNhin",
                table: "CanHo",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GiaThue",
                table: "CanHo");

            migrationBuilder.DropColumn(
                name: "TamNhin",
                table: "CanHo");

            migrationBuilder.AlterColumn<long>(
                name: "Gia",
                table: "CanHo",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
