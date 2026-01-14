using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLSucKhoe;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;

namespace WebsiteSmartHealthHome.Areas.Admin.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin,Employee")]
    public class ApiQuanLySucKhoeController : ControllerBase
    {
        private readonly IChiSoSucKhoeRepository _chiSoSucKhoeRepository;
        private readonly IToaNhaRepository _toaNhaRepository;
        private readonly ITangRepository _tangRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IEmailService _emailService;
        private readonly ApplicationDbContext _context;

        public ApiQuanLySucKhoeController(
            IChiSoSucKhoeRepository chiSoSucKhoeRepository,
            IToaNhaRepository toaNhaRepository,
            ITangRepository tangRepository,
            ICanHoRepository canHoRepository,
            IHopDongRepository hopDongRepository,
            IKhachHangRepository khachHangRepository,
            IEmailService emailService,
            ApplicationDbContext context)
        {
            _chiSoSucKhoeRepository = chiSoSucKhoeRepository;
            _toaNhaRepository = toaNhaRepository;
            _tangRepository = tangRepository;
            _canHoRepository = canHoRepository;
            _hopDongRepository = hopDongRepository;
            _khachHangRepository = khachHangRepository;
            _emailService = emailService;
            _context = context;
        }

        [HttpGet("tat-ca-chi-so")]
        public async Task<IActionResult> LayTatCaChiSo()
        {
            var chiSo = await _chiSoSucKhoeRepository.LayTatCaAsync();
            var result = chiSo.Select(c => new
            {
                maSucKhoe = c.MaSucKhoe,
                maKH = c.MaKH,
                tenKH = c.KhachHang?.TenKH ?? "Không xác định",
                nhipTim = c.NhipTim_Bpm,
                oxyMau = c.OxyMau_Sp02,
                nhipTho = c.NhipTho_Breath,
                huyetAp = c.HuyetAp_Pressure ?? "-",
                doCanThang = c.DoCanThang_Stress ?? "Không xác định",
                hvr = c.HVR,
                thoiGianDo = c.ThoiGianDo.ToString("dd/MM/yyyy HH:mm:ss")
            });
            return Ok(new { thanhCong = true, data = result });
        }

        [HttpGet("chi-so-theo-ma-kh")]
        public async Task<IActionResult> LayChiSoTheoMaKH(int maKH)
        {
            var chiSo = await _chiSoSucKhoeRepository.LayTheoMaKHAsync(maKH);
            var result = chiSo.Select(c => new
            {
                maSucKhoe = c.MaSucKhoe,
                nhipTim = c.NhipTim_Bpm,
                oxyMau = c.OxyMau_Sp02,
                nhipTho = c.NhipTho_Breath,
                huyetAp = c.HuyetAp_Pressure ?? "-",
                doCanThang = c.DoCanThang_Stress ?? "Không xác định",
                hvr = c.HVR,
                thoiGianDo = c.ThoiGianDo.ToString("dd/MM/yyyy HH:mm:ss")
            });
            return Ok(new { thanhCong = true, data = result });
        }

        [HttpGet("tat-ca-khach-hang")]
        public async Task<IActionResult> LayTatCaKhachHang()
        {
            var kh = await _khachHangRepository.GetAllAsync();
            var result = kh.Select(k => new { maKH = k.MaKH, tenKH = k.TenKH });
            return Ok(new { thanhCong = true, data = result });
        }

        [HttpGet("toa-nha")]
        public async Task<IActionResult> LayToaNha()
        {
            var toas = await _toaNhaRepository.GetAllAsync();
            return Ok(new { thanhCong = true, data = toas });
        }

        [HttpGet("tang-theo-toa")]
        public async Task<IActionResult> LayTangTheoToa(int maToaNha)
        {
            var tangs = await _tangRepository.LayTangTheoMaToaNhaAsync(maToaNha);
            return Ok(new { thanhCong = true, data = tangs });
        }

        [HttpGet("can-ho-theo-tang")]
        public async Task<IActionResult> LayCanHoTheoTang(int maTang)
        {
            var canhos = await _canHoRepository.LayCanHoTheoMaTangAsync(maTang);
            return Ok(new { thanhCong = true, data = canhos });
        }

        [HttpGet("kh-theo-can-ho")]
        public async Task<IActionResult> LayKHTheoCanHo(int maCanHo)
        {
            var khs = await _hopDongRepository.LayListMaKHTheoCanHoAsync(maCanHo);
            var khDetails = await _context.KhachHang
                .Where(k => khs.Contains(k.MaKH))
                .Select(k => new { maKH = k.MaKH, tenKH = k.TenKH })
                .ToListAsync();
            return Ok(new { thanhCong = true, data = khDetails });
        }

        [HttpGet("chi-so-theo-loc")]
        public async Task<IActionResult> LayChiSoTheoLoc(DateTime? batDau, DateTime? ketThuc, int? maToaNha, int? maTang, int? maCanHo, int? maKH, string loaiNguoiDung = "cuDan")
        {
            List<int> listMaKH = new List<int>();

            if (loaiNguoiDung == "khachHang")
            {
                var tatCaKH = await _khachHangRepository.GetAllAsync();
                listMaKH = tatCaKH.Select(k => k.MaKH).Distinct().ToList();
                if (maKH.HasValue)
                {
                    listMaKH = listMaKH.Where(id => id == maKH.Value).ToList();
                }
            }
            else
            {
                if (maKH.HasValue)
                {
                    listMaKH.Add(maKH.Value);
                }
                else if (maCanHo.HasValue)
                {
                    listMaKH = await _hopDongRepository.LayListMaKHTheoCanHoAsync(maCanHo.Value);
                }
                else if (maTang.HasValue)
                {
                    listMaKH = await _hopDongRepository.LayListMaKHTheoTangAsync(maTang.Value);
                }
                else if (maToaNha.HasValue)
                {
                    listMaKH = await _hopDongRepository.LayListMaKHTheoToaNhaAsync(maToaNha.Value);
                }
                else
                {
                    var danhSach = await _khachHangRepository.LayKhachHangCuaHopDonHieuLucgAsync();
                    listMaKH = danhSach.Select(k => k.MaKH).Distinct().ToList();
                }
            }

            if (!listMaKH.Any()) return Ok(new { thanhCong = true, data = new List<object>() });

            var chiSo = await _chiSoSucKhoeRepository.LayTheoListMaKHAsync(listMaKH, batDau, ketThuc);

            var result = new List<object>();
            foreach (var c in chiSo)
            {
                string viTri = "-";
                if (loaiNguoiDung == "cuDan")
                {
                    var hopDong = await _hopDongRepository.layHopDongTheoMaKHdAsync(c.MaKH);
                    if (hopDong?.CanHo != null)
                    {
                        var toa = hopDong.CanHo.Tang?.ToaNha?.TenToaNha ?? "";
                        var tang = hopDong.CanHo.Tang?.TenTang ?? "";
                        var canho = hopDong.CanHo.TenCanHo ?? "";
                        viTri = string.Join(" – ", new[] { toa, tang, canho }.Where(s => !string.IsNullOrEmpty(s)));
                        if (string.IsNullOrWhiteSpace(viTri)) viTri = "-";
                    }
                }

                result.Add(new
                {
                    maSucKhoe = c.MaSucKhoe,
                    maKH = c.MaKH,
                    tenKH = c.KhachHang?.TenKH ?? "Không xác định",
                    viTri = viTri,
                    nhipTim = c.NhipTim_Bpm,
                    oxyMau = c.OxyMau_Sp02,
                    nhipTho = c.NhipTho_Breath,
                    huyetAp = c.HuyetAp_Pressure ?? "-",
                    doCanThang = c.DoCanThang_Stress ?? "Không xác định",
                    hvr = c.HVR,
                    thoiGianDo = c.ThoiGianDo.ToString("dd/MM/yyyy HH:mm:ss")
                });
            }

            return Ok(new { thanhCong = true, data = result });
        }

        [HttpGet("list-kh-theo-loc")]
        public async Task<IActionResult> LayListMaKHTheoLoc(int? maToaNha, int? maTang, int? maCanHo, int? maKH, string loaiNguoiDung = "cuDan")
        {
            List<int> listMaKH = new List<int>();

            if (loaiNguoiDung == "khachHang")
            {
                var tatCaKH = await _khachHangRepository.GetAllAsync();
                listMaKH = tatCaKH.Select(k => k.MaKH).Distinct().ToList();
                if (maKH.HasValue)
                {
                    listMaKH = listMaKH.Where(id => id == maKH.Value).ToList();
                }
            }
            else
            {
                if (maKH.HasValue)
                {
                    listMaKH.Add(maKH.Value);
                }
                else if (maCanHo.HasValue)
                {
                    listMaKH = await _hopDongRepository.LayListMaKHTheoCanHoAsync(maCanHo.Value);
                }
                else if (maTang.HasValue)
                {
                    listMaKH = await _hopDongRepository.LayListMaKHTheoTangAsync(maTang.Value);
                }
                else if (maToaNha.HasValue)
                {
                    listMaKH = await _hopDongRepository.LayListMaKHTheoToaNhaAsync(maToaNha.Value);
                }
                else
                {
                    var danhSach = await _khachHangRepository.LayKhachHangCuaHopDonHieuLucgAsync();
                    listMaKH = danhSach.Select(k => k.MaKH).Distinct().ToList();
                }
            }

            if (!listMaKH.Any())
                return Ok(new { thanhCong = true, data = new List<object>() });

            var result = new List<object>();
            foreach (var makh in listMaKH)
            {
                var kh = await _khachHangRepository.GetByIdAsync(makh);
                string viTri = "-";
                if (loaiNguoiDung == "cuDan")
                {
                    var hopDong = await _hopDongRepository.layHopDongTheoMaKHdAsync(makh);
                    if (hopDong?.CanHo != null)
                    {
                        var toa = hopDong.CanHo.Tang?.ToaNha?.TenToaNha ?? "";
                        var tang = hopDong.CanHo.Tang?.TenTang ?? "";
                        var canho = hopDong.CanHo.TenCanHo ?? "";
                        viTri = string.Join(" – ", new[] { toa, tang, canho }.Where(s => !string.IsNullOrEmpty(s)));
                        if (string.IsNullOrWhiteSpace(viTri)) viTri = "-";
                    }
                }
                result.Add(new
                {
                    maKH = makh,
                    tenKH = kh?.TenKH ?? "Không xác định",
                    viTri = viTri
                });
            }

            return Ok(new { thanhCong = true, data = result.OrderBy(x => ((dynamic)x).tenKH) });
        }

        [HttpGet("goi-y-cu-dan")]
        public async Task<IActionResult> LayGoiYCuDan(string tuKhoa)
        {
            var cuDan = await _context.KhachHang
                .Where(k => k.TenKH.Contains(tuKhoa) || k.MaKH.ToString().Contains(tuKhoa))
                .Select(k => new { maKH = k.MaKH, tenKH = k.TenKH })
                .Take(5)
                .ToListAsync();
            return Ok(cuDan);
        }

        [HttpGet("canh-bao")]
        public async Task<IActionResult> LayCanhBao()
        {
            var chiSo = await _chiSoSucKhoeRepository.LayTatCaAsync();
            var canhBaoList = new List<object>();
            foreach (var c in chiSo)
            {
                var loi = new List<string>();
                if (c.NhipTim_Bpm.HasValue)
                {
                    if (c.NhipTim_Bpm < 60) loi.Add("Nhịp tim thấp (<60)");
                    else if (c.NhipTim_Bpm > 100) loi.Add("Nhịp tim cao (>100)");
                }
                if (c.OxyMau_Sp02.HasValue && c.OxyMau_Sp02 < 95)
                    loi.Add("Oxy máu thấp (<95%)");
                if (c.NhipTho_Breath.HasValue)
                {
                    if (c.NhipTho_Breath < 12) loi.Add("Nhịp thở chậm (<12)");
                    else if (c.NhipTho_Breath > 20) loi.Add("Nhịp thở nhanh (>20)");
                }
                if (!string.IsNullOrEmpty(c.HuyetAp_Pressure) && c.HuyetAp_Pressure != "-")
                {
                    var parts = c.HuyetAp_Pressure.Split('/');
                    if (parts.Length == 2 && double.TryParse(parts[0], out double tamThu) && double.TryParse(parts[1], out double tamTruong))
                    {
                        if (tamThu < 90 || tamThu > 140) loi.Add($"Huyết áp tâm thu bất thường ({tamThu})");
                        if (tamTruong < 60 || tamTruong > 90) loi.Add($"Huyết áp tâm trương bất thường ({tamTruong})");
                    }
                }
                if (!string.IsNullOrEmpty(c.DoCanThang_Stress))
                {
                    if (c.DoCanThang_Stress.Contains("CĂNG THẲNG") || c.DoCanThang_Stress.Contains("CỰC KỲ"))
                        loi.Add($"Căng thẳng cao: {c.DoCanThang_Stress}");
                }
                if (c.HVR.HasValue && c.HVR < 30)
                    loi.Add("HVR thấp (<30ms) - nguy cơ căng thẳng mạn tính");
                if (loi.Count > 0)
                {
                    canhBaoList.Add(new
                    {
                        maKH = c.MaKH,
                        tenKH = c.KhachHang?.TenKH ?? "Không xác định",
                        thoiGianDo = c.ThoiGianDo.ToString("dd/MM/yyyy HH:mm:ss"),
                        canhBao = string.Join(" | ", loi)
                    });
                }
            }
            return Ok(canhBaoList);
        }

        [HttpPost("gui-canh-bao")]
        public async Task<IActionResult> GuiEmailCanhBao([FromBody] GuiCanhBaoDto dto)
        {
            var chiSo = await _chiSoSucKhoeRepository.LayTheoIdAsync(dto.MaSucKhoe);
            if (chiSo == null)
                return Ok(new { success = false, message = "Không tìm thấy dữ liệu đo!" });
            var kh = chiSo.KhachHang;
            if (kh == null || string.IsNullOrEmpty(kh.EmailKH))
                return Ok(new { success = false, message = "Khách hàng không có email!" });
            var loi = new List<string>();
            if (chiSo.NhipTim_Bpm.HasValue)
            {
                if (chiSo.NhipTim_Bpm < 60) loi.Add($"Nhịp tim thấp: {chiSo.NhipTim_Bpm} BPM");
                if (chiSo.NhipTim_Bpm > 100) loi.Add($"Nhịp tim cao: {chiSo.NhipTim_Bpm} BPM");
            }
            if (chiSo.OxyMau_Sp02.HasValue && chiSo.OxyMau_Sp02 < 95)
                loi.Add($"Oxy máu thấp: {chiSo.OxyMau_Sp02}%");
            if (chiSo.NhipTho_Breath.HasValue)
            {
                if (chiSo.NhipTho_Breath < 12) loi.Add($"Nhịp thở chậm: {chiSo.NhipTho_Breath} lần/phút");
                if (chiSo.NhipTho_Breath > 20) loi.Add($"Nhịp thở nhanh: {chiSo.NhipTho_Breath} lần/phút");
            }
            if (!string.IsNullOrEmpty(chiSo.HuyetAp_Pressure) && chiSo.HuyetAp_Pressure != "-")
            {
                var parts = chiSo.HuyetAp_Pressure.Split('/');
                if (parts.Length == 2 && double.TryParse(parts[0], out double tt) && double.TryParse(parts[1], out double td))
                {
                    if (tt < 90 || tt > 140) loi.Add($"Huyết áp tâm thu bất thường: {tt} mmHg");
                    if (td < 60 || td > 90) loi.Add($"Huyết áp tâm trương bất thường: {td} mmHg");
                }
            }
            if (!string.IsNullOrEmpty(chiSo.DoCanThang_Stress) &&
                (chiSo.DoCanThang_Stress.Contains("CĂNG THẲNG") || chiSo.DoCanThang_Stress.Contains("CỰC KỲ")))
                loi.Add($"Căng thẳng nghiêm trọng: {chiSo.DoCanThang_Stress}");
            if (chiSo.HVR.HasValue && chiSo.HVR < 30)
                loi.Add($"HVR thấp: {chiSo.HVR} ms (nguy cơ cao)");
            string loiKhuyen = loi.Count >= 3
                ? "Tình trạng RẤT NGHIÊM TRỌNG! Vui lòng đến bệnh viện NGAY LẬP TỨC!"
                : "Hãy nghỉ ngơi, uống nước, hít thở sâu. Liên hệ bác sĩ nếu không cải thiện.";
            await _emailService.GuiEmailCanhBaoSucKhoeAsync(
               dto.MaSucKhoe,
                kh.EmailKH,
                kh.TenKH ?? "Quý cư dân",
                loi,
                chiSo.ThoiGianDo,
                loiKhuyen
            );
            return Ok(new { success = true, message = "Đã gửi cảnh báo thành công!" });
        }

        [HttpPost("gui-nhac-nho")]
        public async Task<IActionResult> GuiNhacNho([FromBody] GuiNhacNhoDto dto)
        {
            var kh = await _khachHangRepository.GetByIdAsync(dto.MaKH);
            if (kh == null || string.IsNullOrEmpty(kh.EmailKH))
                return Ok(new { success = false, message = "Không tìm thấy email khách hàng!" });
            var chiSoGanNhat = await _chiSoSucKhoeRepository.LayTheoMaKHAsync(dto.MaKH);
            string thoiGianChuaDo = "một thời gian";
            int maSucKhoeGanNhat = 0;
            if (chiSoGanNhat.Any())
            {
                var ganNhat = chiSoGanNhat.OrderByDescending(c => c.ThoiGianDo).First();
                maSucKhoeGanNhat = ganNhat.MaSucKhoe;
                var ngayChuaDo = (DateTime.Now - ganNhat.ThoiGianDo).Days;
                if (ngayChuaDo == 0) thoiGianChuaDo = "hôm nay";
                else if (ngayChuaDo == 1) thoiGianChuaDo = "1 ngày";
                else if (ngayChuaDo < 7) thoiGianChuaDo = $"{ngayChuaDo} ngày";
                else if (ngayChuaDo < 30) thoiGianChuaDo = $"{ngayChuaDo / 7} tuần";
                else thoiGianChuaDo = "hơn một tháng";
            }
            else
            {
                thoiGianChuaDo = "chưa từng";
            }
            await _emailService.GuiEmailNhacNhoDoSucKhoeAsync(
                maSucKhoeGanNhat,
                kh.EmailKH,
                kh.TenKH ?? "Quý cư dân",
                thoiGianChuaDo
            );
            return Ok(new { success = true, message = "Đã gửi nhắc nhở thành công!" });
        }

        [HttpGet("thong-ke")]
        public async Task<IActionResult> LayThongKe(int? maKH)
        {
            IEnumerable<ChiSoSucKhoe> chiSo;
            if (maKH.HasValue)
                chiSo = await _chiSoSucKhoeRepository.LayTheoMaKHAsync(maKH.Value);
            else
                chiSo = await _chiSoSucKhoeRepository.LayTatCaAsync();
            if (!chiSo.Any())
                return Ok(new { message = "Không có dữ liệu" });
            var nhipTimList = chiSo.Where(c => c.NhipTim_Bpm.HasValue).Select(c => c.NhipTim_Bpm.Value).ToList();
            var oxyList = chiSo.Where(c => c.OxyMau_Sp02.HasValue).Select(c => c.OxyMau_Sp02.Value).ToList();
            var nhipThoList = chiSo.Where(c => c.NhipTho_Breath.HasValue).Select(c => c.NhipTho_Breath.Value).ToList();
            var hvrList = chiSo.Where(c => c.HVR.HasValue).Select(c => c.HVR.Value).ToList();
            return Ok(new
            {
                tbNhipTim = nhipTimList.Any() ? Math.Round(nhipTimList.Average(), 1) : 0,
                maxNhipTim = nhipTimList.Any() ? nhipTimList.Max() : 0,
                minNhipTim = nhipTimList.Any() ? nhipTimList.Min() : 0,
                tbOxy = oxyList.Any() ? Math.Round(oxyList.Average(), 1) : 0,
                minOxy = oxyList.Any() ? oxyList.Min() : 0,
                tbNhipTho = nhipThoList.Any() ? Math.Round(nhipThoList.Average(), 1) : 0,
                maxNhipTho = nhipThoList.Any() ? nhipThoList.Max() : 0,
                minNhipTho = nhipThoList.Any() ? nhipThoList.Min() : 0,
                tbHVR = hvrList.Any() ? Math.Round(hvrList.Average(), 1) : 0,
                minHVR = hvrList.Any() ? hvrList.Min() : 0,
                phanTramBatThuong = Math.Round((double)chiSo.Count(c =>
                    (c.NhipTim_Bpm < 60 || c.NhipTim_Bpm > 100) ||
                    (c.OxyMau_Sp02 < 95) ||
                    (c.NhipTho_Breath < 12 || c.NhipTho_Breath > 20) ||
                    c.DoCanThang_Stress?.Contains("CĂNG THẲNG") == true ||
                    (c.HVR < 30)
                ) / chiSo.Count() * 100, 1)
            });
        }
    }

    public class GuiNhacNhoDto
    {
        public int MaKH { get; set; }
    }

    public class GuiCanhBaoDto
    {
        public int MaSucKhoe { get; set; }
    }
}
