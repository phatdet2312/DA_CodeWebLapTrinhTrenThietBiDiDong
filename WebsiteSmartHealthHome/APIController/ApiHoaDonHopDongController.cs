using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiHoaDonHopDongController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;
        private readonly ApplicationDbContext _context;

        public ApiHoaDonHopDongController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
            _context = context;
        }

        // GET: api/ApiHoaDonHopDong/danh-sach?maTrangThai=...
        [HttpGet("danh-sach")]
        public async Task<IActionResult> GetHoaDonHopDongJson(int? maTrangThai = null)
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized(new { thanhCong = false });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null) return NotFound(new { thanhCong = false });

            var hoaDons = await _hdHopDongRepository.GetByMaKHAsync(kh.MaKH);

            if (maTrangThai.HasValue)
            {
                var hoaDonCoTrangThai = await _lsTTHDHDRepository.GetMaHDHDCoTrangThaiMoiNhatAsync(maTrangThai.Value);
                hoaDons = hoaDons.Where(hd => hoaDonCoTrangThai.Contains(hd.MaHDHD)).ToList();
            }

            var result = hoaDons.Select(hd => new
            {
                maHDHD = hd.MaHDHD,
                ngayThanhToan = hd.NgayThanhToan.ToString("dd/MM/yyyy"),
                tenPTTT = hd.PTTT?.TenPT ?? "—",
                tongTien = hd.CT_HDHDs?.Sum(ct => ct.SL * ct.DonGia) ?? 0,
                soMuc = hd.CT_HDHDs?.Count ?? 0,
                tenCanHo = hd.CT_HDHDs?.FirstOrDefault()?.CT_ThanhToan?.CanHo?.TenCanHo ?? "?",
                tenTang = hd.CT_HDHDs?.FirstOrDefault()?.CT_ThanhToan?.CanHo?.Tang?.TenTang ?? "?",
                tenToa = hd.CT_HDHDs?.FirstOrDefault()?.CT_ThanhToan?.CanHo?.Tang?.ToaNha?.TenToaNha ?? "?",
                chiTiet = hd.CT_HDHDs?.Select(ct => new
                {
                    tenLoaiTT = ct.CT_ThanhToan?.LoaiTTHD?.TenLoaiTT ?? "Không xác định",
                    tenKyTT = ct.CT_ThanhToan?.kyTT?.TenKyTT ?? "Không xác định",
                    ct.SL,
                    ct.DonGia
                }).ToList(),
                lichSu = hd.LS_TTHDHDs?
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

        // GET: api/ApiHoaDonHopDong/trang-thai
        [HttpGet("trang-thai")]
        public async Task<IActionResult> LayDanhSachTrangThai()
        {
            var list = await _context.TrangThai.ToListAsync();
            var result = list.Select(tt => new { tt.MaTT, tt.TenTT }).OrderBy(x => x.TenTT);
            return Ok(new { thanhCong = true, data = result });
        }
    }
}
