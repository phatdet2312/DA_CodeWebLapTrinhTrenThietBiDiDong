using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class THANHTOAN111 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoaiTT_TTTTvaMucTT_MaMucTT",
                table: "LoaiTT");

            migrationBuilder.DropTable(
                name: "CT_HDHD");

            migrationBuilder.DropIndex(
                name: "IX_LoaiTT_MaMucTT",
                table: "LoaiTT");

            migrationBuilder.DropColumn(
                name: "MaMucTT",
                table: "LoaiTT");

            migrationBuilder.RenameColumn(
                name: "TenLoạiTT",
                table: "LoaiTT",
                newName: "TenLoaiTT");

            migrationBuilder.AlterColumn<int>(
                name: "MaLoaiTT",
                table: "LoaiTT",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("Relational:ColumnOrder", 0)
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "TenLoaiTT",
                table: "LoaiTT",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<int>(
                name: "TTTTvaMucTTMaMucTT",
                table: "LoaiTT",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UrlIcon",
                table: "LoaiTT",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "GiaThoaThuan",
                table: "HopDong",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "GiaTriCanHo",
                table: "HopDong",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "KyTT",
                columns: table => new
                {
                    MaKyTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKyTT = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyTT", x => x.MaKyTT);
                });

            migrationBuilder.CreateTable(
                name: "CT_ThanhToan",
                columns: table => new
                {
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaKyTT = table.Column<int>(type: "int", nullable: false),
                    Gia = table.Column<long>(type: "bigint", nullable: true),
                    NgayDenHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_ThanhToan", x => new { x.MaLoaiTT, x.MaCanHo, x.MaKyTT });
                    table.ForeignKey(
                        name: "FK_CT_ThanhToan_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_ThanhToan_KyTT_MaKyTT",
                        column: x => x.MaKyTT,
                        principalTable: "KyTT",
                        principalColumn: "MaKyTT",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_ThanhToan_LoaiTT_MaLoaiTT",
                        column: x => x.MaLoaiTT,
                        principalTable: "LoaiTT",
                        principalColumn: "MaLoaiTT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_TTHDHD",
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
                name: "IX_LoaiTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTT",
                column: "TTTTvaMucTTMaMucTT");

            migrationBuilder.CreateIndex(
                name: "IX_CT_ThanhToan_MaCanHo",
                table: "CT_ThanhToan",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_CT_ThanhToan_MaKyTT",
                table: "CT_ThanhToan",
                column: "MaKyTT");

            migrationBuilder.CreateIndex(
                name: "IX_CT_TTHDHD_MaHDHD",
                table: "CT_TTHDHD",
                column: "MaHDHD");

            migrationBuilder.AddForeignKey(
                name: "FK_LoaiTT_TTTTvaMucTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTT",
                column: "TTTTvaMucTTMaMucTT",
                principalTable: "TTTTvaMucTT",
                principalColumn: "MaMucTT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoaiTT_TTTTvaMucTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTT");

            migrationBuilder.DropTable(
                name: "CT_TTHDHD");

            migrationBuilder.DropTable(
                name: "CT_ThanhToan");

            migrationBuilder.DropTable(
                name: "KyTT");

            migrationBuilder.DropIndex(
                name: "IX_LoaiTT_TTTTvaMucTTMaMucTT",
                table: "LoaiTT");

            migrationBuilder.DropColumn(
                name: "TTTTvaMucTTMaMucTT",
                table: "LoaiTT");

            migrationBuilder.DropColumn(
                name: "UrlIcon",
                table: "LoaiTT");

            migrationBuilder.DropColumn(
                name: "GiaThoaThuan",
                table: "HopDong");

            migrationBuilder.DropColumn(
                name: "GiaTriCanHo",
                table: "HopDong");

            migrationBuilder.RenameColumn(
                name: "TenLoaiTT",
                table: "LoaiTT",
                newName: "TenLoạiTT");

            migrationBuilder.AlterColumn<int>(
                name: "MaLoaiTT",
                table: "LoaiTT",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0)
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "TenLoạiTT",
                table: "LoaiTT",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<int>(
                name: "MaMucTT",
                table: "LoaiTT",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.CreateTable(
                name: "CT_HDHD",
                columns: table => new
                {
                    MaHDHD = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<long>(type: "bigint", nullable: false),
                    PhanTramThuc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_HDHD", x => new { x.MaHDHD, x.MaCanHo, x.MaLoaiTT });
                    table.ForeignKey(
                        name: "FK_CT_HDHD_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_HDHD_HD_TTHD_MaHDHD",
                        column: x => x.MaHDHD,
                        principalTable: "HD_TTHD",
                        principalColumn: "MaHDHD",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_HDHD_LoaiTT_MaLoaiTT",
                        column: x => x.MaLoaiTT,
                        principalTable: "LoaiTT",
                        principalColumn: "MaLoaiTT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoaiTT_MaMucTT",
                table: "LoaiTT",
                column: "MaMucTT");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDHD_MaCanHo",
                table: "CT_HDHD",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDHD_MaLoaiTT",
                table: "CT_HDHD",
                column: "MaLoaiTT");

            migrationBuilder.AddForeignKey(
                name: "FK_LoaiTT_TTTTvaMucTT_MaMucTT",
                table: "LoaiTT",
                column: "MaMucTT",
                principalTable: "TTTTvaMucTT",
                principalColumn: "MaMucTT",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
