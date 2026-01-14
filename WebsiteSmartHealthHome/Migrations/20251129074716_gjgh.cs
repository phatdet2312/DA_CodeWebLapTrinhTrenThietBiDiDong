using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class gjgh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoaiTTHD_TTTTvaMucTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD");

            migrationBuilder.DropIndex(
                name: "IX_LoaiTTHD_TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD");

            migrationBuilder.DropColumn(
                name: "TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoaiTTHD_TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD",
                column: "TTTTvaMucTTMaMucTT");

            migrationBuilder.AddForeignKey(
                name: "FK_LoaiTTHD_TTTTvaMucTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD",
                column: "TTTTvaMucTTMaMucTT",
                principalTable: "TTTTvaMucTT",
                principalColumn: "MaMucTT");
        }
    }
}
