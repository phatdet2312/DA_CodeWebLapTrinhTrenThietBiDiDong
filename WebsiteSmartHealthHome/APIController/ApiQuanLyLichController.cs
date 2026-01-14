using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyLich;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLLich;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiLichController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ILichRepository _lichRepository;
        private readonly ISuKienRepository _suKienRepository;

        public ApiLichController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            ILichRepository lichRepository,
            ISuKienRepository suKienRepository)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _lichRepository = lichRepository;
            _suKienRepository = suKienRepository;
        }

        // Helper: Lấy MaKH từ JWT
        private async Task<int?> LayMaKhachHangTuToken()
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return null;

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            return kh?.MaKH;
        }

        // GET: api/ApiLich/danh-sach-lich
        [HttpGet("danh-sach-lich")]
        public async Task<IActionResult> LayDanhSachLich()
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue)
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được khách hàng" });

            var danhSach = await _lichRepository.LayTatCaLichCuaKhachHangAsync(maKH.Value);
            var result = danhSach.Select(l => new
            {
                maLich = l.MaLich,
                tenLich = l.TenLich ?? "Lịch không tên",
                mauSac = l.MauSac ?? "#F28C38",
                moTa = l.MoTa
            });

            return Ok(new { thanhCong = true, danhSach = result });
        }

        // POST: api/ApiLich/them-lich
        [HttpPost("them-lich")]
        public async Task<IActionResult> ThemLich([FromBody] ThemLichModel model)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.TenLich))
                return BadRequest(new { thanhCong = false, thongDiep = "Tên lịch không được để trống" });

            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue)
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được khách hàng" });

            var lichMoi = new Lich
            {
                MaKH = maKH.Value,
                TenLich = model.TenLich.Trim(),
                MauSac = model.MauSac ?? "#F28C38",
                MoTa = model.MoTa?.Trim(),
                ThoiGian = DateTime.Now
            };

            await _lichRepository.ThemLichAsync(lichMoi);

            return Ok(new
            {
                thanhCong = true,
                thongDiep = "Thêm lịch thành công!",
                lich = new
                {
                    maLich = lichMoi.MaLich,
                    tenLich = lichMoi.TenLich,
                    mauSac = lichMoi.MauSac,
                    moTa = lichMoi.MoTa
                }
            });
        }

        // POST: api/ApiLich/sua-lich
        [HttpPost("sua-lich")]
        public async Task<IActionResult> SuaLich([FromBody] SuaLichModel model)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.TenLich))
                return BadRequest(new { thanhCong = false, thongDiep = "Tên lịch không được để trống" });

            var lich = await _lichRepository.LayLichTheoIdAsync(model.MaLich);
            if (lich == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy lịch" });

            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue || lich.MaKH != maKH.Value)
                return Forbid();

            lich.TenLich = model.TenLich.Trim();
            lich.MauSac = model.MauSac;

            await _lichRepository.CapNhatLichAsync(lich);

            return Ok(new
            {
                thanhCong = true,
                thongDiep = "Sửa lịch thành công!",
                lich = new { maLich = lich.MaLich, tenLich = lich.TenLich, mauSac = lich.MauSac }
            });
        }

        // POST: api/ApiLich/xoa-lich
        [HttpPost("xoa-lich")]
        public async Task<IActionResult> XoaLich([FromBody] XoaLichModel model)
        {
            var lich = await _lichRepository.LayLichTheoIdAsync(model.MaLich);
            if (lich == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy lịch" });

            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue || lich.MaKH != maKH.Value)
                return Forbid();

            await _lichRepository.XoaLichAsync(model.MaLich);

            return Ok(new { thanhCong = true, thongDiep = "Xóa lịch thành công" });
        }

        // GET: api/ApiLich/su-kien-trong-thang?nam=2025&thang=12
        [HttpGet("su-kien-trong-thang")]
        public async Task<IActionResult> LaySuKienTrongThang(int nam, int thang)
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue)
                return Unauthorized(new { thanhCong = false });

            var tuNgay = new DateTime(nam, thang, 1);
            var denNgay = tuNgay.AddMonths(1);

            var suKienList = await _suKienRepository.LaySuKienTrongKhoangThoiGianAsync(
                tuNgay.AddMonths(-1), denNgay.AddMonths(1), maKH.Value);

            var result = suKienList.Select(sk => new
            {
                maSuKien = sk.MaSuKien,
                tieuDe = sk.TieuDe,
                ngayBatDau = sk.ThoiGianBatDau.Day,
                thangBatDau = sk.ThoiGianBatDau.Month,
                namBatDau = sk.ThoiGianBatDau.Year,
                ngayKetThuc = sk.ThoiGIanKetThuc.Day,
                thangKetThuc = sk.ThoiGIanKetThuc.Month,
                namKetThuc = sk.ThoiGIanKetThuc.Year,
                mauSac = sk.Lich?.MauSac ?? "#F28C38",
                thoiGian = $"{sk.ThoiGianBatDau:HH:mm} - {sk.ThoiGIanKetThuc:HH:mm}",
                diaDiem = sk.DiaDiem ?? "",
                moTa = sk.MoTa ?? "",
                maLich = sk.MaLich
            });

            return Ok(new { thanhCong = true, suKien = result });
        }

        // POST: api/ApiLich/them-su-kien
        [HttpPost("them-su-kien")]
        public async Task<IActionResult> ThemSuKien([FromBody] SuKienModel model)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.TieuDe))
                return BadRequest(new { thanhCong = false, thongDiep = "Tiêu đề không được để trống" });

            if (model.ThoiGianBatDau >= model.ThoiGianKetThuc)
                return BadRequest(new { thanhCong = false, thongDiep = "Thời gian kết thúc phải sau thời gian bắt đầu" });

            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue) return Unauthorized(new { thanhCong = false });

            var lich = await _lichRepository.LayLichTheoIdAsync(model.MaLich);
            if (lich == null || lich.MaKH != maKH.Value)
                return BadRequest(new { thanhCong = false, thongDiep = "Lịch không hợp lệ" });

            var suKienMoi = new SuKien
            {
                MaLich = model.MaLich,
                TieuDe = model.TieuDe.Trim(),
                ThoiGianBatDau = model.ThoiGianBatDau,
                ThoiGIanKetThuc = model.ThoiGianKetThuc,
                DiaDiem = model.DiaDiem?.Trim(),
                MoTa = model.MoTa?.Trim()
            };

            await _suKienRepository.ThemSuKienAsync(suKienMoi);

            return Ok(new
            {
                thanhCong = true,
                thongDiep = "Thêm sự kiện thành công!",
                suKien = new
                {
                    maSuKien = suKienMoi.MaSuKien,
                    tieuDe = suKienMoi.TieuDe,
                    mauSac = lich.MauSac
                }
            });
        }

        // POST: api/ApiLich/sua-su-kien
        [HttpPost("sua-su-kien")]
        public async Task<IActionResult> SuaSuKien([FromBody] SuaSuKienModel model)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.TieuDe))
                return BadRequest(new { thanhCong = false, thongDiep = "Tiêu đề không được để trống" });

            if (model.ThoiGianBatDau >= model.ThoiGianKetThuc)
                return BadRequest(new { thanhCong = false, thongDiep = "Thời gian kết thúc phải sau thời gian bắt đầu" });

            var suKien = await _suKienRepository.LaySuKienTheoIdAsync(model.MaSuKien);
            if (suKien == null) return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy sự kiện" });

            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue || suKien.Lich?.MaKH != maKH.Value)
                return Forbid();

            var lich = await _lichRepository.LayLichTheoIdAsync(model.MaLich);
            if (lich == null || lich.MaKH != maKH.Value)
                return BadRequest(new { thanhCong = false, thongDiep = "Lịch không hợp lệ" });

            suKien.MaLich = model.MaLich;
            suKien.TieuDe = model.TieuDe.Trim();
            suKien.ThoiGianBatDau = model.ThoiGianBatDau;
            suKien.ThoiGIanKetThuc = model.ThoiGianKetThuc;
            suKien.DiaDiem = model.DiaDiem?.Trim();
            suKien.MoTa = model.MoTa?.Trim();

            await _suKienRepository.CapNhatSuKienAsync(suKien);

            return Ok(new
            {
                thanhCong = true,
                thongDiep = "Sửa sự kiện thành công!",
                suKien = new { maSuKien = suKien.MaSuKien, tieuDe = suKien.TieuDe, mauSac = lich.MauSac }
            });
        }

        // POST: api/ApiLich/xoa-su-kien
        [HttpPost("xoa-su-kien")]
        public async Task<IActionResult> XoaSuKien([FromBody] XoaSuKienModel model)
        {
            var suKien = await _suKienRepository.LaySuKienTheoIdAsync(model.MaSuKien);
            if (suKien == null) return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy sự kiện" });

            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue || suKien.Lich?.MaKH != maKH.Value)
                return Forbid();

            await _suKienRepository.XoaSuKienAsync(model.MaSuKien);

            return Ok(new { thanhCong = true, thongDiep = "Xóa sự kiện thành công" });
        }
    }

    // Các model để nhận dữ liệu từ Flutter
    public class ThemLichModel
    {
        public string TenLich { get; set; } = string.Empty;
        public string? MauSac { get; set; }
        public string? MoTa { get; set; }
    }

    public class SuaLichModel
    {
        public int MaLich { get; set; }
        public string TenLich { get; set; } = string.Empty;
        public string MauSac { get; set; } = "#F28C38";
    }

    public class XoaLichModel
    {
        public int MaLich { get; set; }
    }

    public class SuKienModel
    {
        public int MaLich { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public string? DiaDiem { get; set; }
        public string? MoTa { get; set; }
    }

    public class SuaSuKienModel : SuKienModel
    {
        public int MaSuKien { get; set; }
    }

    public class XoaSuKienModel
    {
        public int MaSuKien { get; set; }
    }
}
