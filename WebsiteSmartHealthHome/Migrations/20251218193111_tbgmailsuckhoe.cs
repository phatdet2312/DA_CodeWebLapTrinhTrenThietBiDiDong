using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class tbgmailsuckhoe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBGmailSucKhoe",
                columns: table => new
                {
                    MaTB = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSucKhoe = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianGui = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBGmailSucKhoe", x => x.MaTB);
                    table.ForeignKey(
                        name: "FK_TBGmailSucKhoe_ChiSoSucKhoe_MaSucKhoe",
                        column: x => x.MaSucKhoe,
                        principalTable: "ChiSoSucKhoe",
                        principalColumn: "MaSucKhoe",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TBGmailSucKhoe_MaSucKhoe",
                table: "TBGmailSucKhoe",
                column: "MaSucKhoe");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBGmailSucKhoe");
        }
    }
}
