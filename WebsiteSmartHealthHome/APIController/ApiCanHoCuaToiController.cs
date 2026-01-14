using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Services.MQTT;
using System.IdentityModel.Tokens.Jwt;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiCanHoCuaToiController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IDSACanHoRepository _dsaCanHoRepository;
        private readonly IDSAPhongRepository _dsaPhongRepository;
        private readonly IPhongRepository _phongRepository;
        private readonly ICT_ThietBiRepository _ctThietBiRepository;
        private readonly IMqttDieuKhienService _mqttDieuKhienService;
        private readonly ApplicationDbContext _context;

        public ApiCanHoCuaToiController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            ICanHoRepository canHoRepository,
            IDSACanHoRepository dsaCanHoRepository,
            IDSAPhongRepository dsaPhongRepository,
            IPhongRepository phongRepository,
            ICT_ThietBiRepository ctThietBiRepository,
            IMqttDieuKhienService mqttDieuKhienService,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _canHoRepository = canHoRepository;
            _dsaCanHoRepository = dsaCanHoRepository;
            _dsaPhongRepository = dsaPhongRepository;
            _phongRepository = phongRepository;
            _ctThietBiRepository = ctThietBiRepository;
            _mqttDieuKhienService = mqttDieuKhienService;
            _context = context;
        }

        // Helper: Lấy MaKH từ JWT token
        private async Task<int?> LayMaKhachHangTuToken()
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return null;

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            return kh?.MaKH;
        }

        // GET: api/ApiCanHoCuaToi/lay-danh-sach-hop-dong
        [HttpGet("lay-danh-sach-hop-dong")]
        public async Task<IActionResult> LayDanhSachHopDongCuaKhach()
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue)
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được khách hàng" });

            var danhSachHopDong = await _hopDongRepository.GetAllAsync();
            var hopDongCuaKhach = danhSachHopDong
                .Where(hd => hd.MaKH == maKH.Value)
                .OrderBy(hd => hd.NgayHieuLuc)
                .ToList();

            var result = hopDongCuaKhach.Select(hd => new
            {
                maHopDong = hd.MaHopDong,
                maCanHo = hd.MaCanHo,
                tenCanHo = hd.CanHo.TenCanHo,
                tenTang = hd.CanHo.Tang.TenTang,
                tenToa = hd.CanHo.Tang.ToaNha.TenToaNha,
                ngayHieuLuc = hd.NgayHieuLuc?.ToString("dd/MM/yyyy"),
                ngayHetHan = hd.NgayHetHan?.ToString("dd/MM/yyyy") ?? "Vĩnh viễn",
                trangThaiHD = hd.TrạngThaiHD == true ? 1 : 0,
                thanhCong = true
            }).ToList();

            return Ok(result);
        }

        // GET: api/ApiCanHoCuaToi/lay-chi-tiet-hop-dong?maHopDong=123
        [HttpGet("lay-chi-tiet-hop-dong")]
        public async Task<IActionResult> LayChiTietHopDong(int maHopDong)
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue)
                return Unauthorized(new { thanhCong = false, thongDiep = "Không xác định được khách hàng" });

            var hopDong = await _hopDongRepository.GetByIdAsync(maHopDong);
            if (hopDong == null || hopDong.MaKH != maKH.Value)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy hợp đồng hoặc không thuộc khách hàng này" });

            var canHo = await _canHoRepository.GetByIdAsync(hopDong.MaCanHo);
            if (canHo == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy căn hộ" });

            // Tính số thành viên
            var ngayHienTai = DateTime.Today;
            var soThanhVien = await _hopDongRepository.GetAllAsync();
            var dem = soThanhVien
                .Count(hd => hd.MaCanHo == hopDong.MaCanHo &&
                             hd.TrạngThaiHD == true &&
                             (!hd.NgayHetHan.HasValue || hd.NgayHetHan.Value >= ngayHienTai));

            var dsAnhPhu = await _dsaCanHoRepository.GetByMaCanHoAsync(hopDong.MaCanHo);

            var result = new
            {
                maHopDong = hopDong.MaHopDong,
                maCanHo = hopDong.MaCanHo,
                tenCanHo = canHo.TenCanHo,
                tenTang = canHo.Tang.TenTang,
                viTriDay = canHo?.ViTriDay ?? 0,
                tenToa = canHo.Tang.ToaNha.TenToaNha,
                giaTriCanHo = hopDong.GiaTriCanHo ?? 0,
                giaThoaThuan = hopDong.GiaThoaThuan ?? 0,
                ngayHieuLuc = hopDong.NgayHieuLuc?.ToString("dd/MM/yyyy") ?? "Chưa cài đặt",
                ngayHetHan = hopDong.NgayHetHan?.ToString("dd/MM/yyyy") ?? "Vĩnh viễn",
                trangThaiHD = hopDong.TrạngThaiHD == null ? "Đã huỷ" :
                              hopDong.TrạngThaiHD == true ? "Hiệu lực" : "Chờ ký",
                trangThaiMa = hopDong.TrạngThaiHD == true ? 1 : 0,
                soThanhVien = dem,
                tenLoaiHopDong = hopDong.LoaiHopDong.TenLoai ?? "Chưa rõ",
                tenVaiTro = hopDong.VaiTroHD.TenVaiTro ?? "?",
                danhSachAnh = dsAnhPhu.Select(a => a.UrlAnh).ToList(),
                urlAnh = canHo.UrlAnh ?? "/AnhHeThong/CanHo/CanHo_Chinh.png",
                thanhCong = true
            };

            return Ok(result);
        }

        // GET: api/ApiCanHoCuaToi/lay-phong-cua-can-ho?maCanHo=123
        [HttpGet("lay-phong-cua-can-ho")]
        public async Task<IActionResult> LayPhongCuaCanHo(int maCanHo)
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue) return Unauthorized(new { thanhCong = false });

            // Kiểm tra hợp đồng hợp lệ của khách hàng với căn hộ này (tùy chọn bảo mật)
            var coHopDong = await _hopDongRepository.GetAllAsync();
            var hopDongHopLe = coHopDong.Any(hd => hd.MaKH == maKH.Value && hd.MaCanHo == maCanHo && hd.TrạngThaiHD == true);
            if (!hopDongHopLe)
                return Ok(new { thanhCong = false, thongDiep = "Bạn không có quyền truy cập căn hộ này" });

            var phongs = await _phongRepository.GetByMaCanHoAsync(maCanHo);

            var result = new List<object>();
            foreach (var phong in phongs)
            {
                var dsAnhPhong = await _dsaPhongRepository.GetByMaPhongAsync(phong.MaPhong);
                result.Add(new
                {
                    maPhong = phong.MaPhong,
                    tenPhong = phong.TenPhong,
                    danhSachAnhPhong = dsAnhPhong.Select(a => a.UrlAnh).ToList()
                });
            }

            return Ok(new { thanhCong = true, phongs = result });
        }

        // GET: api/ApiCanHoCuaToi/lay-thiet-bi-cua-phong?maPhong=123
        [HttpGet("lay-thiet-bi-cua-phong")]
        public async Task<IActionResult> LayThietBiCuaPhong(int maPhong)
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue) return Unauthorized(new { thanhCong = false });

            // Kiểm tra quyền truy cập phòng (có hợp đồng với căn hộ chứa phòng này)
            var phong = await _phongRepository.GetByIdAsync(maPhong);
            if (phong == null) return NotFound(new { thanhCong = false });

            var coQuyen = await _hopDongRepository.GetAllAsync();
            var hopDongHopLe = coQuyen.Any(hd => hd.MaKH == maKH.Value && hd.MaCanHo == phong.MaCanHo && hd.TrạngThaiHD == true);
            if (!hopDongHopLe)
                return Ok(new { thanhCong = false, thongDiep = "Bạn không có quyền truy cập phòng này" });

            // Gửi yêu cầu báo cáo trạng thái realtime (giống web)
            await _mqttDieuKhienService.YeuCauBaoCaoTrangThaiAsync(maPhong);

            // Đợi 3 giây để thiết bị trả lời (giống web)
            await Task.Delay(3000);

            var thietBiList = await _ctThietBiRepository.LayThietBiTheoPhongAsync(maPhong);

            var result = thietBiList.Select(tb => new
            {
                maCT = tb.MaCT,
                tenThietBi = tb.TenThietBi,
                loaiThietBi = tb.LoaiThietBi.TenLoai,
                icon = tb.LoaiThietBi.Icon ?? "bi-plug-fill",
                trangThai = tb.TrangThai,
                nhietDo = tb.NhietDo,
                amLuong = tb.AmLuong,
                doMoRem = tb.DoMoRem,
                thoigianthaydoi = tb.ThoiGianThayDoi,
                thoigianonlinecuoi = tb.ThoigianOnlineCuoi,
                isOnline = (DateTime.Now - tb.ThoigianOnlineCuoi).TotalSeconds <= 20
            }).ToList();

            return Ok(new { success = true, data = result });
        }

        // POST: api/ApiCanHoCuaToi/cap-nhat-trang-thai-thiet-bi
        [HttpPost("cap-nhat-trang-thai-thiet-bi")]
        public async Task<IActionResult> CapNhatTrangThaiThietBi([FromForm] int maCT, [FromForm] bool trangThai)
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue) return Unauthorized(new { success = false });

            var tb = await _ctThietBiRepository.GetByIdAsync(maCT);
            if (tb == null) return NotFound(new { success = false, message = "Không tìm thấy thiết bị" });

            // Kiểm tra quyền
            var phong = await _phongRepository.GetByIdAsync(tb.MaPhong);
            var coQuyen = await _hopDongRepository.GetAllAsync();
            var hopDongHopLe = coQuyen.Any(hd => hd.MaKH == maKH.Value && hd.MaCanHo == phong?.MaCanHo && hd.TrạngThaiHD == true);
            if (!hopDongHopLe)
                return Ok(new { success = false, message = "Không có quyền điều khiển thiết bị này" });

            tb.TrangThai = trangThai;
            tb.ThoiGianThayDoi = DateTime.Now;
            await _ctThietBiRepository.CapNhatAsync(tb);

            string lenh = trangThai ? "BAT" : "TAT";
            await _mqttDieuKhienService.GuiLenhThietBiAsync(maCT, lenh);

            return Ok(new { success = true });
        }

        // POST: api/ApiCanHoCuaToi/cap-nhat-gia-tri-thiet-bi
        [HttpPost("cap-nhat-gia-tri-thiet-bi")]
        public async Task<IActionResult> CapNhatGiaTriThietBi([FromForm] int maCT, [FromForm] string loaiCapNhat, [FromForm] int giaTri)
        {
            var maKH = await LayMaKhachHangTuToken();
            if (!maKH.HasValue) return Unauthorized(new { success = false });

            var tb = await _ctThietBiRepository.GetByIdAsync(maCT);
            if (tb == null) return NotFound(new { success = false });

            // Kiểm tra quyền
            var phong = await _phongRepository.GetByIdAsync(tb.MaPhong);
            var coQuyen = await _hopDongRepository.GetAllAsync();
            var hopDongHopLe = coQuyen.Any(hd => hd.MaKH == maKH.Value && hd.MaCanHo == phong?.MaCanHo && hd.TrạngThaiHD == true);
            if (!hopDongHopLe)
                return Ok(new { success = false, message = "Không có quyền điều khiển thiết bị này" });

            switch (loaiCapNhat.ToLower())
            {
                case "nhietdo": tb.NhietDo = giaTri; break;
                case "amluong": tb.AmLuong = giaTri; break;
                case "domorem": tb.DoMoRem = giaTri; break;
                default: return BadRequest(new { success = false, message = "Loại cập nhật không hợp lệ" });
            }

            tb.ThoiGianThayDoi = DateTime.Now;
            await _ctThietBiRepository.CapNhatAsync(tb);

            await _mqttDieuKhienService.GuiLenhThietBiAsync(maCT, loaiCapNhat.ToUpper(), giaTri);

            return Ok(new { success = true });
        }
    }
}
