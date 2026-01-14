using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class fff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaKy_MaCanHo_MaDV",
                table: "CT_HDDV");

            migrationBuilder.DropIndex(
                name: "IX_CT_HDDV_MaKy_MaCanHo_MaDV",
                table: "CT_HDDV");

            migrationBuilder.AddForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaCanHo_MaKy_MaDV",
                table: "CT_HDDV",
                columns: new[] { "MaCanHo", "MaKy", "MaDV" },
                principalTable: "CT_DichVu",
                principalColumns: new[] { "MaCanHo", "MaDV", "MaKy" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaCanHo_MaKy_MaDV",
                table: "CT_HDDV");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDDV_MaKy_MaCanHo_MaDV",
                table: "CT_HDDV",
                columns: new[] { "MaKy", "MaCanHo", "MaDV" });

            migrationBuilder.AddForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaKy_MaCanHo_MaDV",
                table: "CT_HDDV",
                columns: new[] { "MaKy", "MaCanHo", "MaDV" },
                principalTable: "CT_DichVu",
                principalColumns: new[] { "MaCanHo", "MaDV", "MaKy" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}
