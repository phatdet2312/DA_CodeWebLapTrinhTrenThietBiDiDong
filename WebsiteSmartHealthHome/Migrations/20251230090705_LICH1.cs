using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class LICH1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ThoiGianGui",
                table: "NhacNhoThongBaoThong",
                newName: "ThoiGianNhac");

            migrationBuilder.RenameColumn(
                name: "MaTB",
                table: "NhacNhoThongBaoThong",
                newName: "MaNhacNho");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ThoiGianNhac",
                table: "NhacNhoThongBaoThong",
                newName: "ThoiGianGui");

            migrationBuilder.RenameColumn(
                name: "MaNhacNho",
                table: "NhacNhoThongBaoThong",
                newName: "MaTB");
        }
    }
}
