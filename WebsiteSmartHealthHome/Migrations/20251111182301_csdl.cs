using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebsiteSmartHealthHome.Migrations
{
    /// <inheritdoc />
    public partial class csdl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SDT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSuperAdmin = table.Column<bool>(type: "bit", nullable: false),
                    ThoiGianBatDauOnline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianOffline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThaiHoatDong = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BannerQuangCao",
                columns: table => new
                {
                    MaAQC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlDichDen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BannerQuangCao", x => x.MaAQC);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucNoiThat",
                columns: table => new
                {
                    MaDMNT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDMNT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    TTDeXuat = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucNoiThat", x => x.MaDMNT);
                });

            migrationBuilder.CreateTable(
                name: "GmailThongBao",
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
                    table.PrimaryKey("PK_GmailThongBao", x => x.MaTB);
                });

            migrationBuilder.CreateTable(
                name: "HienTrang",
                columns: table => new
                {
                    MaHienTrang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHienTrang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MucDo = table.Column<int>(type: "int", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HienTrang", x => x.MaHienTrang);
                });

            migrationBuilder.CreateTable(
                name: "LoaiHopDong",
                columns: table => new
                {
                    MaLoaiHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiHopDong", x => x.MaLoaiHD);
                });

            migrationBuilder.CreateTable(
                name: "MaXacThuc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaXacNhan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianHetHan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaSuDung = table.Column<bool>(type: "bit", nullable: false),
                    SoLanThu = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaXacThuc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PTTT",
                columns: table => new
                {
                    MaPT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PTTT", x => x.MaPT);
                });

            migrationBuilder.CreateTable(
                name: "ToaNha",
                columns: table => new
                {
                    MaToaNha = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenToaNha = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    TTDeXuat = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToaNha", x => x.MaToaNha);
                });

            migrationBuilder.CreateTable(
                name: "TrangThai",
                columns: table => new
                {
                    MaTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrangThai", x => x.MaTT);
                });

            migrationBuilder.CreateTable(
                name: "TTTTvaMucTT",
                columns: table => new
                {
                    MaMucTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MucDo = table.Column<int>(type: "int", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TTTTvaMucTT", x => x.MaMucTT);
                });

            migrationBuilder.CreateTable(
                name: "VaiTroHD",
                columns: table => new
                {
                    MaVaitroHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTroHD", x => x.MaVaitroHD);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KhachHang",
                columns: table => new
                {
                    MaKH = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenKH = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinhKH = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DiaChiKH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DTKH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailKH = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KhachHang", x => x.MaKH);
                    table.ForeignKey(
                        name: "FK_KhachHang_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenNV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinhNV = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DiaChiNV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DTNV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailNV = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhanVien", x => x.MaNV);
                    table.ForeignKey(
                        name: "FK_NhanVien_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NoiThat",
                columns: table => new
                {
                    MaNoiThat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDMNT = table.Column<int>(type: "int", nullable: false),
                    TenNoiThat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Gia = table.Column<long>(type: "bigint", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TTDeXuat = table.Column<bool>(type: "bit", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoiThat", x => x.MaNoiThat);
                    table.ForeignKey(
                        name: "FK_NoiThat_DanhMucNoiThat_MaDMNT",
                        column: x => x.MaDMNT,
                        principalTable: "DanhMucNoiThat",
                        principalColumn: "MaDMNT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tang",
                columns: table => new
                {
                    MaTang = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaToaNha = table.Column<int>(type: "int", nullable: false),
                    TenTang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoHanhLang = table.Column<int>(type: "int", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    TTDeXuat = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tang", x => x.MaTang);
                    table.ForeignKey(
                        name: "FK_Tang_ToaNha_MaToaNha",
                        column: x => x.MaToaNha,
                        principalTable: "ToaNha",
                        principalColumn: "MaToaNha",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LoaiTT",
                columns: table => new
                {
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoạiTT = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaMucTT = table.Column<int>(type: "int", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiTT", x => x.MaLoaiTT);
                    table.ForeignKey(
                        name: "FK_LoaiTT_TTTTvaMucTT_MaMucTT",
                        column: x => x.MaMucTT,
                        principalTable: "TTTTvaMucTT",
                        principalColumn: "MaMucTT",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BanBe",
                columns: table => new
                {
                    MaKHGui = table.Column<int>(type: "int", nullable: false),
                    MaKHNhan = table.Column<int>(type: "int", nullable: false),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayDongY = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BanBe", x => new { x.MaKHGui, x.MaKHNhan });
                    table.ForeignKey(
                        name: "FK_BanBe_KhachHang_MaKHGui",
                        column: x => x.MaKHGui,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH");
                    table.ForeignKey(
                        name: "FK_BanBe_KhachHang_MaKHNhan",
                        column: x => x.MaKHNhan,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH");
                });

            migrationBuilder.CreateTable(
                name: "LapChat",
                columns: table => new
                {
                    MaLapChat = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<int>(type: "int", nullable: true),
                    MaNV = table.Column<int>(type: "int", nullable: true),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvatarNhom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnhNen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayTat = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LapChat", x => x.MaLapChat);
                    table.ForeignKey(
                        name: "FK_LapChat_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH");
                    table.ForeignKey(
                        name: "FK_LapChat_NhanVien_MaNV",
                        column: x => x.MaNV,
                        principalTable: "NhanVien",
                        principalColumn: "MaNV");
                });

            migrationBuilder.CreateTable(
                name: "VaiTroNhanVien",
                columns: table => new
                {
                    MaVTNV = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNV = table.Column<int>(type: "int", nullable: false),
                    ChucVu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTroNhanVien", x => x.MaVTNV);
                    table.ForeignKey(
                        name: "FK_VaiTroNhanVien_NhanVien_MaNV",
                        column: x => x.MaNV,
                        principalTable: "NhanVien",
                        principalColumn: "MaNV",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CanHo",
                columns: table => new
                {
                    MaCanHo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTang = table.Column<int>(type: "int", nullable: false),
                    MaHienTrang = table.Column<int>(type: "int", nullable: true),
                    TenCanHo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ViTriDay = table.Column<int>(type: "int", nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    Gia = table.Column<long>(type: "bigint", nullable: false),
                    MaMucTT = table.Column<int>(type: "int", nullable: true),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dai = table.Column<double>(type: "float", nullable: true),
                    Rong = table.Column<double>(type: "float", nullable: true),
                    Cao = table.Column<double>(type: "float", nullable: true),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TTDeXuat = table.Column<bool>(type: "bit", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanHo", x => x.MaCanHo);
                    table.ForeignKey(
                        name: "FK_CanHo_HienTrang_MaHienTrang",
                        column: x => x.MaHienTrang,
                        principalTable: "HienTrang",
                        principalColumn: "MaHienTrang",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CanHo_TTTTvaMucTT_MaMucTT",
                        column: x => x.MaMucTT,
                        principalTable: "TTTTvaMucTT",
                        principalColumn: "MaMucTT");
                    table.ForeignKey(
                        name: "FK_CanHo_Tang_MaTang",
                        column: x => x.MaTang,
                        principalTable: "Tang",
                        principalColumn: "MaTang",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_LapChat",
                columns: table => new
                {
                    MaLapChat = table.Column<int>(type: "int", nullable: false),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayThemThanhVien = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayXoaTin = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_LapChat", x => new { x.MaLapChat, x.MaKH });
                    table.ForeignKey(
                        name: "FK_CT_LapChat_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_LapChat_LapChat_MaLapChat",
                        column: x => x.MaLapChat,
                        principalTable: "LapChat",
                        principalColumn: "MaLapChat",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_NoiThat",
                columns: table => new
                {
                    MaNoiThat = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaHienTrang = table.Column<int>(type: "int", nullable: false),
                    SL = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CT_NoiThat", x => new { x.MaNoiThat, x.MaCanHo, x.MaHienTrang });
                    table.ForeignKey(
                        name: "FK_CT_NoiThat_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_NoiThat_HienTrang_MaHienTrang",
                        column: x => x.MaHienTrang,
                        principalTable: "HienTrang",
                        principalColumn: "MaHienTrang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CT_NoiThat_NoiThat_MaNoiThat",
                        column: x => x.MaNoiThat,
                        principalTable: "NoiThat",
                        principalColumn: "MaNoiThat",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DSA_CanHo",
                columns: table => new
                {
                    MaAnh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DSA_CanHo", x => x.MaAnh);
                    table.ForeignKey(
                        name: "FK_DSA_CanHo_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HopDong",
                columns: table => new
                {
                    MaHopDong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaLoaiHD = table.Column<int>(type: "int", nullable: false),
                    MaVaiTroHD = table.Column<int>(type: "int", nullable: false),
                    MaNV = table.Column<int>(type: "int", nullable: true),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayXuLyDuKien = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiaChiKyHopDong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SDTNhanLienLac = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SoLanDoiTT = table.Column<int>(type: "int", nullable: false),
                    TrạngThaiHD = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopDong", x => x.MaHopDong);
                    table.ForeignKey(
                        name: "FK_HopDong_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HopDong_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HopDong_LoaiHopDong_MaLoaiHD",
                        column: x => x.MaLoaiHD,
                        principalTable: "LoaiHopDong",
                        principalColumn: "MaLoaiHD",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HopDong_NhanVien_MaNV",
                        column: x => x.MaNV,
                        principalTable: "NhanVien",
                        principalColumn: "MaNV");
                    table.ForeignKey(
                        name: "FK_HopDong_VaiTroHD_MaVaiTroHD",
                        column: x => x.MaVaiTroHD,
                        principalTable: "VaiTroHD",
                        principalColumn: "MaVaitroHD",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Phong",
                columns: table => new
                {
                    MaPhong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    TenPhong = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TTHienThi = table.Column<bool>(type: "bit", nullable: false),
                    TTDeXuat = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phong", x => x.MaPhong);
                    table.ForeignKey(
                        name: "FK_Phong_CanHo_MaCanHo",
                        column: x => x.MaCanHo,
                        principalTable: "CanHo",
                        principalColumn: "MaCanHo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TinNhan",
                columns: table => new
                {
                    MaTin = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaLapChat = table.Column<int>(type: "int", nullable: false),
                    MaKH = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayGui = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TinNhan", x => x.MaTin);
                    table.ForeignKey(
                        name: "FK_TinNhan_CT_LapChat_MaLapChat_MaKH",
                        columns: x => new { x.MaLapChat, x.MaKH },
                        principalTable: "CT_LapChat",
                        principalColumns: new[] { "MaLapChat", "MaKH" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DSA_NoiThat",
                columns: table => new
                {
                    MaAnh = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaNoiThat = table.Column<int>(type: "int", nullable: false),
                    MaHienTrang = table.Column<int>(type: "int", nullable: false),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoiThat = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DSA_NoiThat", x => x.MaAnh);
                    table.ForeignKey(
                        name: "FK_DSA_NoiThat_CT_NoiThat_MaCanHo_MoiThat_MaHienTrang",
                        columns: x => new { x.MaCanHo, x.MoiThat, x.MaHienTrang },
                        principalTable: "CT_NoiThat",
                        principalColumns: new[] { "MaNoiThat", "MaCanHo", "MaHienTrang" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HD_TTHD",
                columns: table => new
                {
                    MaHDHD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHopDong = table.Column<int>(type: "int", nullable: true),
                    MaPT = table.Column<int>(type: "int", nullable: true),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayXuLyDuKien = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                name: "TBGmailHD",
                columns: table => new
                {
                    MaTB = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHopDong = table.Column<int>(type: "int", nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianGui = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBGmailHD", x => x.MaTB);
                    table.ForeignKey(
                        name: "FK_TBGmailHD_HopDong_MaHopDong",
                        column: x => x.MaHopDong,
                        principalTable: "HopDong",
                        principalColumn: "MaHopDong",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DSA_Phong",
                columns: table => new
                {
                    MaAnh = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaPhong = table.Column<int>(type: "int", nullable: false),
                    UrlAnh = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DSA_Phong", x => x.MaAnh);
                    table.ForeignKey(
                        name: "FK_DSA_Phong_Phong_MaPhong",
                        column: x => x.MaPhong,
                        principalTable: "Phong",
                        principalColumn: "MaPhong",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FileChat",
                columns: table => new
                {
                    MaFile = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaTin = table.Column<int>(type: "int", nullable: false),
                    TenFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LoaiFile = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    KichThuoc = table.Column<long>(type: "bigint", nullable: false),
                    DuongDan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileChat", x => x.MaFile);
                    table.ForeignKey(
                        name: "FK_FileChat_TinNhan_MaTin",
                        column: x => x.MaTin,
                        principalTable: "TinNhan",
                        principalColumn: "MaTin",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CT_HDHD",
                columns: table => new
                {
                    MaHDHD = table.Column<int>(type: "int", nullable: false),
                    MaCanHo = table.Column<int>(type: "int", nullable: false),
                    MaLoaiTT = table.Column<int>(type: "int", nullable: false),
                    PhanTramThuc = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<long>(type: "bigint", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "LS_TTHDHD",
                columns: table => new
                {
                    MaLS = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHDHD = table.Column<int>(type: "int", nullable: false),
                    MaTT = table.Column<int>(type: "int", nullable: true),
                    ThoiGianThayDoi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LS_TTHDHD", x => x.MaLS);
                    table.ForeignKey(
                        name: "FK_LS_TTHDHD_HD_TTHD_MaHDHD",
                        column: x => x.MaHDHD,
                        principalTable: "HD_TTHD",
                        principalColumn: "MaHDHD",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LS_TTHDHD_TrangThai_MaTT",
                        column: x => x.MaTT,
                        principalTable: "TrangThai",
                        principalColumn: "MaTT",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "LS_TaiFile",
                columns: table => new
                {
                    MaLST = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaFile = table.Column<int>(type: "int", nullable: false),
                    MaLapChat = table.Column<int>(type: "int", nullable: true),
                    MaKH = table.Column<int>(type: "int", nullable: true),
                    NgayTai = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LS_TaiFile", x => x.MaLST);
                    table.ForeignKey(
                        name: "FK_LS_TaiFile_CT_LapChat_MaLapChat_MaKH",
                        columns: x => new { x.MaLapChat, x.MaKH },
                        principalTable: "CT_LapChat",
                        principalColumns: new[] { "MaLapChat", "MaKH" });
                    table.ForeignKey(
                        name: "FK_LS_TaiFile_FileChat_MaFile",
                        column: x => x.MaFile,
                        principalTable: "FileChat",
                        principalColumn: "MaFile",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TB_GmailHDHD",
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
                    table.PrimaryKey("PK_TB_GmailHDHD", x => x.MaTB);
                    table.ForeignKey(
                        name: "FK_TB_GmailHDHD_LS_TTHDHD_MaLS",
                        column: x => x.MaLS,
                        principalTable: "LS_TTHDHD",
                        principalColumn: "MaLS",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BanBe_MaKHNhan",
                table: "BanBe",
                column: "MaKHNhan");

            migrationBuilder.CreateIndex(
                name: "IX_CanHo_MaHienTrang",
                table: "CanHo",
                column: "MaHienTrang");

            migrationBuilder.CreateIndex(
                name: "IX_CanHo_MaMucTT",
                table: "CanHo",
                column: "MaMucTT");

            migrationBuilder.CreateIndex(
                name: "IX_CanHo_MaTang",
                table: "CanHo",
                column: "MaTang");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDHD_MaCanHo",
                table: "CT_HDHD",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_CT_HDHD_MaLoaiTT",
                table: "CT_HDHD",
                column: "MaLoaiTT");

            migrationBuilder.CreateIndex(
                name: "IX_CT_LapChat_MaKH",
                table: "CT_LapChat",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_CT_NoiThat_MaCanHo",
                table: "CT_NoiThat",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_CT_NoiThat_MaHienTrang",
                table: "CT_NoiThat",
                column: "MaHienTrang");

            migrationBuilder.CreateIndex(
                name: "IX_DSA_CanHo_MaCanHo",
                table: "DSA_CanHo",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_DSA_NoiThat_MaCanHo_MoiThat_MaHienTrang",
                table: "DSA_NoiThat",
                columns: new[] { "MaCanHo", "MoiThat", "MaHienTrang" });

            migrationBuilder.CreateIndex(
                name: "IX_DSA_Phong_MaPhong",
                table: "DSA_Phong",
                column: "MaPhong");

            migrationBuilder.CreateIndex(
                name: "IX_FileChat_MaTin",
                table: "FileChat",
                column: "MaTin");

            migrationBuilder.CreateIndex(
                name: "IX_HD_TTHD_MaHopDong",
                table: "HD_TTHD",
                column: "MaHopDong");

            migrationBuilder.CreateIndex(
                name: "IX_HD_TTHD_MaPT",
                table: "HD_TTHD",
                column: "MaPT");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaCanHo",
                table: "HopDong",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaKH",
                table: "HopDong",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaLoaiHD",
                table: "HopDong",
                column: "MaLoaiHD");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaNV",
                table: "HopDong",
                column: "MaNV");

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_MaVaiTroHD",
                table: "HopDong",
                column: "MaVaiTroHD");

            migrationBuilder.CreateIndex(
                name: "IX_KhachHang_UserId",
                table: "KhachHang",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LapChat_MaKH",
                table: "LapChat",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_LapChat_MaNV",
                table: "LapChat",
                column: "MaNV");

            migrationBuilder.CreateIndex(
                name: "IX_LoaiTT_MaMucTT",
                table: "LoaiTT",
                column: "MaMucTT");

            migrationBuilder.CreateIndex(
                name: "IX_LS_TaiFile_MaFile",
                table: "LS_TaiFile",
                column: "MaFile");

            migrationBuilder.CreateIndex(
                name: "IX_LS_TaiFile_MaLapChat_MaKH",
                table: "LS_TaiFile",
                columns: new[] { "MaLapChat", "MaKH" });

            migrationBuilder.CreateIndex(
                name: "IX_LS_TTHDHD_MaHDHD",
                table: "LS_TTHDHD",
                column: "MaHDHD");

            migrationBuilder.CreateIndex(
                name: "IX_LS_TTHDHD_MaTT",
                table: "LS_TTHDHD",
                column: "MaTT");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_UserId",
                table: "NhanVien",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_NoiThat_MaDMNT",
                table: "NoiThat",
                column: "MaDMNT");

            migrationBuilder.CreateIndex(
                name: "IX_Phong_MaCanHo",
                table: "Phong",
                column: "MaCanHo");

            migrationBuilder.CreateIndex(
                name: "IX_Tang_MaToaNha",
                table: "Tang",
                column: "MaToaNha");

            migrationBuilder.CreateIndex(
                name: "IX_TB_GmailHDHD_MaLS",
                table: "TB_GmailHDHD",
                column: "MaLS");

            migrationBuilder.CreateIndex(
                name: "IX_TBGmailHD_MaHopDong",
                table: "TBGmailHD",
                column: "MaHopDong");

            migrationBuilder.CreateIndex(
                name: "IX_TinNhan_MaLapChat_MaKH",
                table: "TinNhan",
                columns: new[] { "MaLapChat", "MaKH" });

            migrationBuilder.CreateIndex(
                name: "IX_VaiTroNhanVien_MaNV",
                table: "VaiTroNhanVien",
                column: "MaNV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BanBe");

            migrationBuilder.DropTable(
                name: "BannerQuangCao");

            migrationBuilder.DropTable(
                name: "CT_HDHD");

            migrationBuilder.DropTable(
                name: "DSA_CanHo");

            migrationBuilder.DropTable(
                name: "DSA_NoiThat");

            migrationBuilder.DropTable(
                name: "DSA_Phong");

            migrationBuilder.DropTable(
                name: "GmailThongBao");

            migrationBuilder.DropTable(
                name: "LS_TaiFile");

            migrationBuilder.DropTable(
                name: "MaXacThuc");

            migrationBuilder.DropTable(
                name: "TB_GmailHDHD");

            migrationBuilder.DropTable(
                name: "TBGmailHD");

            migrationBuilder.DropTable(
                name: "VaiTroNhanVien");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "LoaiTT");

            migrationBuilder.DropTable(
                name: "CT_NoiThat");

            migrationBuilder.DropTable(
                name: "Phong");

            migrationBuilder.DropTable(
                name: "FileChat");

            migrationBuilder.DropTable(
                name: "LS_TTHDHD");

            migrationBuilder.DropTable(
                name: "NoiThat");

            migrationBuilder.DropTable(
                name: "TinNhan");

            migrationBuilder.DropTable(
                name: "HD_TTHD");

            migrationBuilder.DropTable(
                name: "TrangThai");

            migrationBuilder.DropTable(
                name: "DanhMucNoiThat");

            migrationBuilder.DropTable(
                name: "CT_LapChat");

            migrationBuilder.DropTable(
                name: "HopDong");

            migrationBuilder.DropTable(
                name: "PTTT");

            migrationBuilder.DropTable(
                name: "LapChat");

            migrationBuilder.DropTable(
                name: "CanHo");

            migrationBuilder.DropTable(
                name: "LoaiHopDong");

            migrationBuilder.DropTable(
                name: "VaiTroHD");

            migrationBuilder.DropTable(
                name: "KhachHang");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "HienTrang");

            migrationBuilder.DropTable(
                name: "TTTTvaMucTT");

            migrationBuilder.DropTable(
                name: "Tang");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ToaNha");
        }
    }
}
