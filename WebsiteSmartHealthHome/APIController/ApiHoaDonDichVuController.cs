using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiHoaDonDichVuController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHD_DichVuRepository _hdDichVuRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
        private readonly ApplicationDbContext _context;

        public ApiHoaDonDichVuController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IHD_DichVuRepository hdDichVuRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _hdDichVuRepository = hdDichVuRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;
            _context = context;
        }

        // GET: api/ApiHoaDonDichVu/danh-sach?maTrangThai=...
        [HttpGet("danh-sach")]
        public async Task<IActionResult> GetHoaDonDichVuJson(int? maTrangThai = null)
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var hoaDons = await _hdDichVuRepository.GetByMaKHAsync(kh.MaKH);

            if (maTrangThai.HasValue)
            {
                var hoaDonCoTrangThai = await _lsTTHDDVRepository.GetMaHDDVCoTrangThaiMoiNhatAsync(maTrangThai.Value);
                hoaDons = hoaDons.Where(hd => hoaDonCoTrangThai.Contains(hd.MaHDDV)).ToList();
            }

            var result = hoaDons.Select(hd => new
            {
                maHDDV = hd.MaHDDV,
                ngayThanhToan = hd.NgayThanhToan.ToString("dd/MM/yyyy"),
                tenPTTT = hd.PTTT?.TenPT ?? "—",
                tongTien = hd.CT_HDDVs?.Sum(ct => ct.SL * ct.DonGia) ?? 0,
                soMuc = hd.CT_HDDVs?.Count ?? 0,
                tenCanHo = hd.CT_HDDVs?.FirstOrDefault()?.CT_DichVu?.CanHo?.TenCanHo ?? "?",
                tenTang = hd.CT_HDDVs?.FirstOrDefault()?.CT_DichVu?.CanHo?.Tang?.TenTang ?? "?",
                tenToa = hd.CT_HDDVs?.FirstOrDefault()?.CT_DichVu?.CanHo?.Tang?.ToaNha?.TenToaNha ?? "?",
                chiTiet = hd.CT_HDDVs?.Select(ct => new
                {
                    tenDV = ct.CT_DichVu?.DichVu?.TenDV ?? "Không xác định",
                    tenKy = ct.CT_DichVu?.ky?.TenKy ?? "Không xác định",
                    ct.SL,
                    ct.DonGia
                }).ToList(),
                lichSu = hd.LS_TTHDDVs?
                    .OrderByDescending(ls => ls.ThoiGianThayDoi)
                    .Select(ls => new
                    {
                        tenTrangThai = ls.TrangThai?.TenTT ?? "Không xác định",
                        thoiGian = ls.ThoiGianThayDoi.ToString("dd/MM/yyyy HH:mm"),
                        ls.GhiChu
                    }).ToList()
            }).ToList();

            return Ok(new { thanhCong = true, data = result });
        }

        // GET: api/ApiHoaDonDichVu/trang-thai
        [HttpGet("trang-thai")]
        public async Task<IActionResult> LayDanhSachTrangThai()
        {
            var list = await _context.TrangThai.ToListAsync();
            var result = list.Select(tt => new { tt.MaTT, tt.TenTT }).OrderBy(x => x.TenTT);
            return Ok(new { thanhCong = true, data = result });
        }
    }
}
