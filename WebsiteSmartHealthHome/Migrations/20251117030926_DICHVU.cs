using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class DICHVU : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DichVu",
                columns: table => new
                {
                    MaDV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDV = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlIcon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DichVu", x => x.MaDV);
                });

            migrationBuilder.CreateTable(
                name: "HD_DichVu",
                columns: table => new
                {
                    MaHDDV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    MaPT = table.Column<int>(type: "int", nullable: false),
                    NgayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HD_DichVu", x => x.MaHDDV);
                    table.ForeignKey(
                        name: "FK_HD_DichVu_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HD_DichVu_PTTT_MaPT",
                        column: x => x.MaPT,
                        principalTable: "PTTT",
                        principalColumn: "MaPT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ky",
                columns: table => new
                {
                    MaKy = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ky", x => x.MaKy);
                });

            migrationBuilder.CreateTable(
                name: "LS_TTHDDV",
                columns: table => new
                {
                    MaLS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHDDV = table.Column<int>(type: "int", nullable: false),
                    MaTT = table.Column<int>(type: "int", nullable: false),
                    ThoiGianThayDoi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LS_TTHDDV", x => x.MaLS);
                    table.ForeignKey(
                        name: "FK_LS_TTHDDV_HD_DichVu_MaHDDV",
                        column: x => x.MaHDDV,
                        principalTable: "HD_DichVu",
                        principalColumn: "MaHDDV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LS_TTHDDV_TrangThai_MaTT",
                        column: x => x.MaTT,
                        principalTable: "TrangThai",
                        principalColumn: "MaTT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_DichVu",
                columns: table => new
                {
                    MaKy = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaDV = table.Column<int>(type: "int", nullable: false),
                    Gia = table.Column<long>(type: "bigint", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_DichVu", x => new { x.MaCanHo, x.MaDV, x.MaKy });
                    table.ForeignKey(
                        name: "FK_CT_DichVu_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_DichVu_DichVu_MaDV",
                        column: x => x.MaDV,
                        principalTable: "DichVu",
                        principalColumn: "MaDV",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_DichVu_Ky_MaKy",
                        column: x => x.MaKy,
                        principalTable: "Ky",
                        principalColumn: "MaKy",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBGmailHDDV",
                columns: table => new
                {
                    MaTB = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLS = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianGui = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBGmailHDDV", x => x.MaTB);
                    table.ForeignKey(
                        name: "FK_TBGmailHDDV_LS_TTHDDV_MaLS",
                        column: x => x.MaLS,
                        principalTable: "LS_TTHDDV",
                        principalColumn: "MaLS",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_HDDV",
                columns: table => new
                {
                    MaHDDV = table.Column<int>(type: "int", nullable: false),
                    MaKy = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaDV = table.Column<int>(type: "int", nullable: false),
                    SL = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_HDDV", x => new { x.MaCanHo, x.MaKy, x.MaDV, x.MaHDDV });
                    table.ForeignKey(
                        name: "FK_CT_HDDV_CT_DichVu_MaKy_MaCanHo_MaDV",
                        columns: x => new { x.MaKy, x.MaCanHo, x.MaDV },
                        principalTable: "CT_DichVu",
                        principalColumns: new[] { "MaCanHo", "MaDV", "MaKy" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_HDDV_HD_DichVu_MaHDDV",
                        column: x => x.MaHDDV,
                        principalTable: "HD_DichVu",
                        principalColumn: "MaHDDV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CT_DichVu_MaDV",
                table: "CT_DichVu",
                column: "MaDV");

            migrationBuilder.CreateIndex(
                name: "IX_CT_DichVu_MaKy",
                table: "CT_DichVu",
                column: "MaKy");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDDV_MaHDDV",
                table: "CT_HDDV",
                column: "MaHDDV");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDDV_MaKy_MaCanHo_MaDV",
                table: "CT_HDDV",
                columns: new[] { "MaKy", "MaCanHo", "MaDV" });

            migrationBuilder.CreateIndex(
                name: "IX_HD_DichVu_MaKH",
                table: "HD_DichVu",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_HD_DichVu_MaPT",
                table: "HD_DichVu",
                column: "MaPT");

            migrationBuilder.CreateIndex(
                name: "IX_LS_TTHDDV_MaHDDV",
                table: "LS_TTHDDV",
                column: "MaHDDV");

            migrationBuilder.CreateIndex(
                name: "IX_LS_TTHDDV_MaTT",
                table: "LS_TTHDDV",
                column: "MaTT");

            migrationBuilder.CreateIndex(
                name: "IX_TBGmailHDDV_MaLS",
                table: "TBGmailHDDV",
                column: "MaLS");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CT_HDDV");

            migrationBuilder.DropTable(
                name: "TBGmailHDDV");

            migrationBuilder.DropTable(
                name: "CT_DichVu");

            migrationBuilder.DropTable(
                name: "LS_TTHDDV");

            migrationBuilder.DropTable(
                name: "DichVu");

            migrationBuilder.DropTable(
                name: "Ky");

            migrationBuilder.DropTable(
                name: "HD_DichVu");
        }
    }
}
