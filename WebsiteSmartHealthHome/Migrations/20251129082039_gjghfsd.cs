using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class gjghfsd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LS_TTHDHD_HD_TTHD_MaHDHD",
                table: "LS_TTHDHD");

            migrationBuilder.DropTable(
                name: "CT_TTHDHD");

            migrationBuilder.DropTable(
                name: "HD_TTHD");

            migrationBuilder.CreateTable(
                name: "HD_HopDong",
                columns: table => new
                {
                    MaHDHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHopDong = table.Column<int>(type: "int", nullable: true),
                    MaPT = table.Column<int>(type: "int", nullable: true),
                    NgayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HD_HopDong", x => x.MaHDHD);
                    table.ForeignKey(
                        name: "FK_HD_HopDong_HopDong_MaHopDong",
                        column: x => x.MaHopDong,
                        principalTable: "HopDong",
                        principalColumn: "MaHopDong",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_HD_HopDong_PTTT_MaPT",
                        column: x => x.MaPT,
                        principalTable: "PTTT",
                        principalColumn: "MaPT",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CT_HDHD",
                columns: table => new
                {
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaKyTT = table.Column<int>(type: "int", nullable: false),
                    MaHDHD = table.Column<int>(type: "int", nullable: false),
                    SL = table.Column<int>(type: "int", nullable: false),
                    PhanTramThuc = table.Column<int>(type: "int", nullable: true),
                    DonGia = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_HDHD", x => new { x.MaLoaiTT, x.MaCanHo, x.MaKyTT, x.MaHDHD });
                    table.ForeignKey(
                        name: "FK_CT_HDHD_CT_ThanhToan_MaLoaiTT_MaCanHo_MaKyTT",
                        columns: x => new { x.MaLoaiTT, x.MaCanHo, x.MaKyTT },
                        principalTable: "CT_ThanhToan",
                        principalColumns: new[] { "MaLoaiTT", "MaCanHo", "MaKyTT" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_HDHD_HD_HopDong_MaHDHD",
                        column: x => x.MaHDHD,
                        principalTable: "HD_HopDong",
                        principalColumn: "MaHDHD",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDHD_MaHDHD",
                table: "CT_HDHD",
                column: "MaHDHD");

            migrationBuilder.CreateIndex(
                name: "IX_HD_HopDong_MaHopDong",
                table: "HD_HopDong",
                column: "MaHopDong");

            migrationBuilder.CreateIndex(
                name: "IX_HD_HopDong_MaPT",
                table: "HD_HopDong",
                column: "MaPT");

            migrationBuilder.AddForeignKey(
                name: "FK_LS_TTHDHD_HD_HopDong_MaHDHD",
                table: "LS_TTHDHD",
                column: "MaHDHD",
                principalTable: "HD_HopDong",
                principalColumn: "MaHDHD",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LS_TTHDHD_HD_HopDong_MaHDHD",
                table: "LS_TTHDHD");

            migrationBuilder.DropTable(
                name: "CT_HDHD");

            migrationBuilder.DropTable(
                name: "HD_HopDong");

            migrationBuilder.CreateTable(
                name: "HD_TTHD",
                columns: table => new
                {
                    MaHDHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHopDong = table.Column<int>(type: "int", nullable: true),
                    MaPT = table.Column<int>(type: "int", nullable: true),
                    NgayThanhToan = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HD_TTHD", x => x.MaHDHD);
                    table.ForeignKey(
                        name: "FK_HD_TTHD_HopDong_MaHopDong",
                        column: x => x.MaHopDong,
                        principalTable: "HopDong",
                        principalColumn: "MaHopDong",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_HD_TTHD_PTTT_MaPT",
                        column: x => x.MaPT,
                        principalTable: "PTTT",
                        principalColumn: "MaPT",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CT_TTHDHD",
                columns: table => new
                {
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaKyTT = table.Column<int>(type: "int", nullable: false),
                    MaHDHD = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<long>(type: "bigint", nullable: false),
                    PhanTramThuc = table.Column<int>(type: "int", nullable: true),
                    SL = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_TTHDHD", x => new { x.MaLoaiTT, x.MaCanHo, x.MaKyTT, x.MaHDHD });
                    table.ForeignKey(
                        name: "FK_CT_TTHDHD_CT_ThanhToan_MaLoaiTT_MaCanHo_MaKyTT",
                        columns: x => new { x.MaLoaiTT, x.MaCanHo, x.MaKyTT },
                        principalTable: "CT_ThanhToan",
                        principalColumns: new[] { "MaLoaiTT", "MaCanHo", "MaKyTT" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_TTHDHD_HD_TTHD_MaHDHD",
                        column: x => x.MaHDHD,
                        principalTable: "HD_TTHD",
                        principalColumn: "MaHDHD",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CT_TTHDHD_MaHDHD",
                table: "CT_TTHDHD",
                column: "MaHDHD");

            migrationBuilder.CreateIndex(
                name: "IX_HD_TTHD_MaHopDong",
                table: "HD_TTHD",
                column: "MaHopDong");

            migrationBuilder.CreateIndex(
                name: "IX_HD_TTHD_MaPT",
                table: "HD_TTHD",
                column: "MaPT");

            migrationBuilder.AddForeignKey(
                name: "FK_LS_TTHDHD_HD_TTHD_MaHDHD",
                table: "LS_TTHDHD",
                column: "MaHDHD",
                principalTable: "HD_TTHD",
                principalColumn: "MaHDHD",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
