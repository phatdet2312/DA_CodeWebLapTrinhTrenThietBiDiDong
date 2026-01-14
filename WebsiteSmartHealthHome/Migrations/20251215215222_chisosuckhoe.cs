using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class chisosuckhoe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChiSoSucKhoe",
                columns: table => new
                {
                    MaSucKhoe = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    NhipTim_Bpm = table.Column<int>(type: "int", nullable: true),
                    OxyMau_Sp02 = table.Column<int>(type: "int", nullable: true),
                    NhipTho_Breath = table.Column<int>(type: "int", nullable: true),
                    HuyetAp_Pressure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoCanThang_Stress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HVR = table.Column<int>(type: "int", nullable: true),
                    ThoiGianDo = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiSoSucKhoe", x => x.MaSucKhoe);
                    table.ForeignKey(
                        name: "FK_ChiSoSucKhoe_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiSoSucKhoe_MaKH",
                table: "ChiSoSucKhoe",
                column: "MaKH");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiSoSucKhoe");
        }
    }
}
