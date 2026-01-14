using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class ffffeée : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaKy_MaCanHo_MaDV",
                table: "CT_HDDV");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV");

            migrationBuilder.AlterColumn<int>(
                name: "MaDV",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0)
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

            migrationBuilder.AlterColumn<int>(
                name: "MaKy",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1)
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV",
                columns: new[] { "MaDV", "MaKy", "MaCanHo", "MaHDDV" });

            migrationBuilder.AddForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaDV_MaKy_MaCanHo",
                table: "CT_HDDV",
                columns: new[] { "MaDV", "MaKy", "MaCanHo" },
                principalTable: "CT_DichVu",
                principalColumns: new[] { "MaCanHo", "MaDV", "MaKy" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CT_HDDV_CT_DichVu_MaDV_MaKy_MaCanHo",
                table: "CT_HDDV");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV");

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
                .Annotation("Relational:ColumnOrder", 0)
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "MaDV",
                table: "CT_HDDV",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CT_HDDV",
                table: "CT_HDDV",
                columns: new[] { "MaKy", "MaCanHo", "MaDV", "MaHDDV" });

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
