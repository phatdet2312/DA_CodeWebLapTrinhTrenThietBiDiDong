using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class ffffeéeh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaDV_MaKy_MaCanHo",
                table: "CT_HDDV");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CT_DichVu",
                table: "CT_DichVu");

            migrationBuilder.DropIndex(
                name: "IX_CT_DichVu_MaDV",
                table: "CT_DichVu");

            migrationBuilder.AlterColumn<int>(
                name: "MaCanHo",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1)
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<int>(
                name: "MaKy",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV",
                columns: new[] { "MaDV", "MaCanHo", "MaKy", "MaHDDV" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CT_DichVu",
                table: "CT_DichVu",
                columns: new[] { "MaDV", "MaCanHo", "MaKy" });

            migrationBuilder.CreateIndex(
                name: "IX_CT_DichVu_MaCanHo",
                table: "CT_DichVu",
                column: "MaCanHo");

            migrationBuilder.AddForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaDV_MaCanHo_MaKy",
                table: "CT_HDDV",
                columns: new[] { "MaDV", "MaCanHo", "MaKy" },
                principalTable: "CT_DichVu",
                principalColumns: new[] { "MaDV", "MaCanHo", "MaKy" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaDV_MaCanHo_MaKy",
                table: "CT_HDDV");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CT_DichVu",
                table: "CT_DichVu");

            migrationBuilder.DropIndex(
                name: "IX_CT_DichVu_MaCanHo",
                table: "CT_DichVu");

            migrationBuilder.AlterColumn<int>(
                name: "MaKy",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1)
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<int>(
                name: "MaCanHo",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV",
                columns: new[] { "MaDV", "MaKy", "MaCanHo", "MaHDDV" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CT_DichVu",
                table: "CT_DichVu",
                columns: new[] { "MaCanHo", "MaDV", "MaKy" });

            migrationBuilder.CreateIndex(
                name: "IX_CT_DichVu_MaDV",
                table: "CT_DichVu",
                column: "MaDV");

            migrationBuilder.AddForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaDV_MaKy_MaCanHo",
                table: "CT_HDDV",
                columns: new[] { "MaDV", "MaKy", "MaCanHo" },
                principalTable: "CT_DichVu",
                principalColumns: new[] { "MaCanHo", "MaDV", "MaKy" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}
