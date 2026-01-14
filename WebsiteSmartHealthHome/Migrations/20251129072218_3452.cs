using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class _3452 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_ThanhToan_LoaiTT_MaLoaiTT",
                table: "CT_ThanhToan");

            migrationBuilder.DropTable(
                name: "LoaiTT");

            migrationBuilder.CreateTable(
                name: "LoaiTTHD",
                columns: table => new
                {
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiTT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    UrlIcon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TTTTvaMucTTMaMucTT = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiTTHD", x => x.MaLoaiTT);
                    table.ForeignKey(
                        name: "FK_LoaiTTHD_TTTTvaMucTT_TTTTvaMucTTMaMucTT",
                        column: x => x.TTTTvaMucTTMaMucTT,
                        principalTable: "TTTTvaMucTT",
                        principalColumn: "MaMucTT");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoaiTTHD_TTTTvaMucTTMaMucTT",
                table: "LoaiTTHD",
                column: "TTTTvaMucTTMaMucTT");

            migrationBuilder.AddForeignKey(
                name: "FK_CT_ThanhToan_LoaiTTHD_MaLoaiTT",
                table: "CT_ThanhToan",
                column: "MaLoaiTT",
                principalTable: "LoaiTTHD",
                principalColumn: "MaLoaiTT",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_ThanhToan_LoaiTTHD_MaLoaiTT",
                table: "CT_ThanhToan");

            migrationBuilder.DropTable(
                name: "LoaiTTHD");

            migrationBuilder.CreateTable(
                name: "LoaiTT",
                columns: table => new
                {
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    TTTTvaMucTTMaMucTT = table.Column<int>(type: "int", nullable: true),
                    TenLoaiTT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlIcon = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiTT", x => x.MaLoaiTT);
                    table.ForeignKey(
                        name: "FK_LoaiTT_TTTTvaMucTT_TTTTvaMucTTMaMucTT",
                        column: x => x.TTTTvaMucTTMaMucTT,
                        principalTable: "TTTTvaMucTT",
                        principalColumn: "MaMucTT");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoaiTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTT",
                column: "TTTTvaMucTTMaMucTT");

            migrationBuilder.AddForeignKey(
                name: "FK_CT_ThanhToan_LoaiTT_MaLoaiTT",
                table: "CT_ThanhToan",
                column: "MaLoaiTT",
                principalTable: "LoaiTT",
                principalColumn: "MaLoaiTT",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
