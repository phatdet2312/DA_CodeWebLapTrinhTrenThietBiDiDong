using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class gggg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DSA_NoiThat_CT_NoiThat_MaCanHo_MoiThat_MaHienTrang",
                table: "DSA_NoiThat");

            migrationBuilder.DropIndex(
                name: "IX_DSA_NoiThat_MaCanHo_MoiThat_MaHienTrang",
                table: "DSA_NoiThat");

            migrationBuilder.AlterColumn<int>(
                name: "MaHienTrang",
                table: "CT_NoiThat",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<int>(
                name: "MaCanHo",
                table: "CT_NoiThat",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "MaNoiThat",
                table: "CT_NoiThat",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.CreateIndex(
                name: "IX_DSA_NoiThat_MoiThat_MaCanHo_MaHienTrang",
                table: "DSA_NoiThat",
                columns: new[] { "MoiThat", "MaCanHo", "MaHienTrang" });

            migrationBuilder.AddForeignKey(
                name: "FK_DSA_NoiThat_CT_NoiThat_MoiThat_MaCanHo_MaHienTrang",
                table: "DSA_NoiThat",
                columns: new[] { "MoiThat", "MaCanHo", "MaHienTrang" },
                principalTable: "CT_NoiThat",
                principalColumns: new[] { "MaNoiThat", "MaCanHo", "MaHienTrang" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DSA_NoiThat_CT_NoiThat_MoiThat_MaCanHo_MaHienTrang",
                table: "DSA_NoiThat");

            migrationBuilder.DropIndex(
                name: "IX_DSA_NoiThat_MoiThat_MaCanHo_MaHienTrang",
                table: "DSA_NoiThat");

            migrationBuilder.AlterColumn<int>(
                name: "MaHienTrang",
                table: "CT_NoiThat",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<int>(
                name: "MaCanHo",
                table: "CT_NoiThat",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "MaNoiThat",
                table: "CT_NoiThat",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.CreateIndex(
                name: "IX_DSA_NoiThat_MaCanHo_MoiThat_MaHienTrang",
                table: "DSA_NoiThat",
                columns: new[] { "MaCanHo", "MoiThat", "MaHienTrang" });

            migrationBuilder.AddForeignKey(
                name: "FK_DSA_NoiThat_CT_NoiThat_MaCanHo_MoiThat_MaHienTrang",
                table: "DSA_NoiThat",
                columns: new[] { "MaCanHo", "MoiThat", "MaHienTrang" },
                principalTable: "CT_NoiThat",
                principalColumns: new[] { "MaNoiThat", "MaCanHo", "MaHienTrang" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}
