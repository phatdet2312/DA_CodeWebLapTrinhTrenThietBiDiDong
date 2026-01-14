using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class LICH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Lich",
                columns: table => new
                {
                    MaLich = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    TenLich = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MauSac = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lich", x => x.MaLich);
                    table.ForeignKey(
                        name: "FK_Lich_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuKien",
                columns: table => new
                {
                    MaSuKien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLich = table.Column<int>(type: "int", nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGIanKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiaDiem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuKien", x => x.MaSuKien);
                    table.ForeignKey(
                        name: "FK_SuKien_Lich_MaLich",
                        column: x => x.MaLich,
                        principalTable: "Lich",
                        principalColumn: "MaLich",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_NguoiThamGia",
                columns: table => new
                {
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    MaSuKien = table.Column<int>(type: "int", nullable: false),
                    VaiTroSuKien = table.Column<int>(type: "int", nullable: false),
                    ThoiGianThamGia = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_NguoiThamGia", x => new { x.MaKH, x.MaSuKien });
                    table.ForeignKey(
                        name: "FK_CT_NguoiThamGia_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH");
                    table.ForeignKey(
                        name: "FK_CT_NguoiThamGia_SuKien_MaSuKien",
                        column: x => x.MaSuKien,
                        principalTable: "SuKien",
                        principalColumn: "MaSuKien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhacNhoThongBaoThong",
                columns: table => new
                {
                    MaTB = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSuKien = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianGui = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhacNhoThongBaoThong", x => x.MaTB);
                    table.ForeignKey(
                        name: "FK_NhacNhoThongBaoThong_SuKien_MaSuKien",
                        column: x => x.MaSuKien,
                        principalTable: "SuKien",
                        principalColumn: "MaSuKien",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CT_NguoiThamGia_MaSuKien",
                table: "CT_NguoiThamGia",
                column: "MaSuKien");

            migrationBuilder.CreateIndex(
                name: "IX_Lich_MaKH",
                table: "Lich",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_NhacNhoThongBaoThong_MaSuKien",
                table: "NhacNhoThongBaoThong",
                column: "MaSuKien");

            migrationBuilder.CreateIndex(
                name: "IX_SuKien_MaLich",
                table: "SuKien",
                column: "MaLich");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CT_NguoiThamGia");

            migrationBuilder.DropTable(
                name: "NhacNhoThongBaoThong");

            migrationBuilder.DropTable(
                name: "SuKien");

            migrationBuilder.DropTable(
                name: "Lich");
        }
    }
}
