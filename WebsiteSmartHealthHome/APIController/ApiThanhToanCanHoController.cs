using System.Security.Claims;
using Azure.Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Controllers;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.VnPay;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.VnPay;
using System.IdentityModel.Tokens.Jwt;

namespace WebsiteSmartHealthHome.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ApiThanhToanCanHoController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly ILoaiHopDongRepository _loaiHopDongRepository;
        private readonly IVaiTroHDRepository _vaiTroHDRepository;
        private readonly ICT_ThanhToanRepository _ctThanhToanRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ICT_HDHDRepository _ctHdhdRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;
        private readonly IPTTTRepository _ptttRepository;
        private readonly IKyTTRepository _kyTTRepository;
        private readonly ILoaiTTHDRepository _loaiTTHDRepository;
        private readonly IVnPayService _vnPayService;
        private readonly ApplicationDbContext _context;

        public ApiThanhToanCanHoController(
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            ICanHoRepository canHoRepository,
            IHopDongRepository hopDongRepository,
            ILoaiHopDongRepository loaiHopDongRepository,
            IVaiTroHDRepository vaiTroHDRepository,
            ICT_ThanhToanRepository ctThanhToanRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ICT_HDHDRepository ctHdhdRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository,
            IPTTTRepository ptttRepository,
            IKyTTRepository kyTTRepository,
            ILoaiTTHDRepository loaiTTHDRepository,
            IVnPayService vnPayService,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _canHoRepository = canHoRepository;
            _hopDongRepository = hopDongRepository;
            _loaiHopDongRepository = loaiHopDongRepository;
            _vaiTroHDRepository = vaiTroHDRepository;
            _ctThanhToanRepository = ctThanhToanRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _ctHdhdRepository = ctHdhdRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
            _ptttRepository = ptttRepository;
            _kyTTRepository = kyTTRepository;
            _loaiTTHDRepository = loaiTTHDRepository;
            _vnPayService = vnPayService;
            _context = context;
        }

        [HttpGet("lay-danh-sach-pttt")]
        public async Task<IActionResult> LayDanhSachPTTT()
        {
            var ds = await _ptttRepository.GetAllAsync();
            return Ok(new { success = true, data = ds.Select(p => new { p.MaPT, p.TenPT }) });
        }

        // Giống hệt XacNhanThanhToanMuaThue trên web
        [HttpPost("xac-nhan-thanh-toan")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> XacNhanThanhToan([FromBody] ThanhToanRequestModel model)
        {
            if (model.MaCanHoList == null || model.LoaiList == null || model.MaCanHoList.Length != model.LoaiList.Length || model.MaCanHoList.Length == 0)
                return Ok(new { thanhCong = false, thongDiep = "Dữ liệu không hợp lệ!" });

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Ok(new { thanhCong = false, thongDiep = "Không xác định được người dùng" });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Ok(new { thanhCong = false, thongDiep = "Không tìm thấy tài khoản" });

            var kh = await _khachHangRepository.GetByUserIdAsync(userId);
            if (kh == null)
                return Ok(new { thanhCong = false, thongDiep = "Không tìm thấy khách hàng" });

            // === COPY 100% LOGIC TỪ XacNhanThanhToanMuaThue CỦA BẠN ===
            var hopDongList = new List<HopDong>();
            var ctThanhToanList = new List<(CT_ThanhToan ct, long conThieu)>();
            long tongTienThanhToan = 0;

            var loaiTTTraTruoc = await _loaiTTHDRepository.LayLoaiTTHDTuTenAsync("Đặt cọc");
            var kyTTCoc = await _kyTTRepository.LayKyTTTuTenAsync("Cọc");

            var trangThaiDaThanhToan = await LayMaTrangThaiTheoTen("Đã thanh toán");
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");

            var maHDHDDaThanhToan = await _lsTTHDHDRepository.GetMaHDHDDaThanhToanAsync(trangThaiDaThanhToan);
            var hoaDonDangXuLy = await _lsTTHDHDRepository.GetMaHDDHDangThanhToanGanDayAsync(trangThaiDangThanhToan, TimeSpan.FromSeconds(45));
            var hoaDonBiKhoa = maHDHDDaThanhToan.Union(hoaDonDangXuLy).ToHashSet();

            for (int i = 0; i < model.MaCanHoList.Length; i++)
            {
                int maCanHo = model.MaCanHoList[i];
                int maKyTT = kyTTCoc.MaKyTT;
                var canHo = await _canHoRepository.GetByIdAsync(maCanHo);
                var ct = new CT_ThanhToan();
                ct = await _ctThanhToanRepository.GetByIdAsync(loaiTTTraTruoc.MaLoaiTT, maCanHo, maKyTT);
                if (ct == null)
                {
                    var ctThanhToan = new CT_ThanhToan
                    {
                        MaLoaiTT = loaiTTTraTruoc.MaLoaiTT,
                        MaCanHo = canHo.MaCanHo,
                        MaKyTT = kyTTCoc.MaKyTT,
                        Gia = 1000000,
                        NgayDenHan = DateTime.Now.AddDays(1),
                        GhiChu = "Tiền cọc đặt mua/thuê căn hộ"
                    };
                    await _ctThanhToanRepository.AddAsync(ctThanhToan);
                    ct = await _ctThanhToanRepository.GetByIdAsync(loaiTTTraTruoc.MaLoaiTT, maCanHo, maKyTT);
                }

                long tongDaThanhToan = await _ctHdhdRepository.GetTongDaThanhToanTuHoaDonDaHoanTatAsync(loaiTTTraTruoc.MaLoaiTT, maCanHo, maKyTT, hoaDonBiKhoa);
                long conThieu = ct.Gia.Value - tongDaThanhToan;
                if (conThieu > 0)
                {
                    ctThanhToanList.Add((ct, conThieu));
                }
            }

            if (!ctThanhToanList.Any())
                return Ok(new { thanhCong = false, thongDiep = "Căn hộ đã được đặt cọc hoặc đang có người thanh toán! thử lại sau 1p!" });

            var loaiMua = await _loaiHopDongRepository.LayLoaiHoDongTuTenAsync("Mua/Bán");
            var loaiThue = await _loaiHopDongRepository.LayLoaiHoDongTuTenAsync("Thuê");
            var vaiTroMua = await _vaiTroHDRepository.LayVaiTriHDTuTenAsync("Người mua");
            var vaiTroThue = await _vaiTroHDRepository.LayVaiTriHDTuTenAsync("Người thuê");

            if (loaiTTTraTruoc == null || kyTTCoc == null)
                return Ok(new { thanhCong = false, thongDiep = "Không tìm thấy loại trả trước hoặc kỳ cọc!" });

            for (int i = 0; i < model.MaCanHoList.Length; i++)
            {
                var canHo = await _canHoRepository.GetByIdAsync(model.MaCanHoList[i]);
                if (canHo == null) continue;

                bool laMua = model.LoaiList[i] == "mua";
                long gia = laMua ? (canHo.Gia ?? 0) : (canHo.GiaThue ?? 0);
                if (gia <= 0) continue;

                tongTienThanhToan += 1000000;

                bool? trangThaiHD = null;
                if (model.TenTT == "Chờ thanh toán")
                {
                    trangThaiHD = false;
                }

                var hopDong = new HopDong
                {
                    MaKH = kh.MaKH,
                    MaCanHo = canHo.MaCanHo,
                    MaLoaiHD = laMua ? loaiMua.MaLoaiHD : loaiThue.MaLoaiHD,
                    MaVaiTroHD = laMua ? vaiTroMua.MaVaitroHD : vaiTroThue.MaVaitroHD,
                    GiaTriCanHo = canHo.Gia,
                    GiaThoaThuan = gia,
                    NgayLap = DateTime.Now,
                    NgayXuLyDuKien = DateTime.Now.AddDays(1),
                    SDTNhanLienLac = kh.DTKH,
                    SoLanDoiTT = 0,
                    TrạngThaiHD = trangThaiHD
                };
                await _hopDongRepository.AddAsync(hopDong);
                hopDongList.Add(hopDong);
            }

            if (!hopDongList.Any())
                return Ok(new { thanhCong = false, thongDiep = "Không có căn hộ hợp lệ để thanh toán!" });

            var layHopDongVuaTao = new HopDong();
            if (model.MaCanHoList.Any())
            {
                layHopDongVuaTao = await _hopDongRepository.LayHopDongTuaMaKhachHangVaMaCanHoAsync(kh.MaKH, model.MaCanHoList[0]);
            }

            var hoaDon = new HD_HopDong
            {
                MaHopDong = layHopDongVuaTao.MaHopDong,
                MaPT = model.MaPT,
                NgayThanhToan = DateTime.Now,
                GhiChu = "CanHoList:" + string.Join(",", model.MaCanHoList)
            };
            await _hdHopDongRepository.AddAsync(hoaDon);
            await _context.SaveChangesAsync();

            var chiTiets = ctThanhToanList.Select(item => new CT_HDHD
            {
                MaLoaiTT = loaiTTTraTruoc.MaLoaiTT,
                MaCanHo = item.ct.MaCanHo,
                MaKyTT = item.ct.MaKyTT,
                MaHDHD = hoaDon.MaHDHD,
                SL = 1,
                DonGia = item.conThieu
            }).ToList();
            await _ctHdhdRepository.AddRangeAsync(chiTiets);

            int maTT = await LayMaTrangThaiTheoTen(model.TenTT ?? "Đang thanh toán");
            var lichSu = new LS_TTHDHD
            {
                MaHDHD = hoaDon.MaHDHD,
                MaTT = maTT,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = "Tạo hoá đơn đặt cọc mua/thuê căn hộ"
            };
            await _lsTTHDHDRepository.AddAsync(lichSu);

            return Ok(new
            {
                thanhCong = true,
                thongDiep = $"Tạo thành công {hopDongList.Count} hợp đồng và hoá đơn cọc!",
                tongTien = tongTienThanhToan,
                maHoaDon = hoaDon.MaHDHD
            });
        }

        // Giống hệt TaoHoaDonVaChuyenVnpay trên web
        [HttpPost("tao-hoa-don-va-chuyen-vnpay")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> TaoHoaDonVaChuyenVnpay([FromBody] ThanhToanRequestModel model)
        {
            // Gọi xác nhận trước
            var ketQua = await XacNhanThanhToan(model);
            var jsonResult = ketQua as OkObjectResult;
            var data = jsonResult?.Value as dynamic;

            if (data == null || !data.thanhCong)
            {
                return Ok(new { thanhCong = false, thongDiep = data?.thongDiep ?? "Lỗi hệ thống" });
            }

            var tongTien = data.tongTien;
            var maHoaDon = data.maHoaDon;

            var thongTinThanhToan = new PaymentInformationModel
            {
                OrderId = maHoaDon,
                Amount = tongTien,
                OrderDescription = $"Đặt cọc mua/thuê căn hộ - Hoá đơn #{maHoaDon}",
                OrderType = "buy_rent_deposit",
                Name = "Đặt cọc căn hộ|buy_rent_deposit"
            };

            var urlVnpay = _vnPayService.CreatePaymentUrl(thongTinThanhToan, HttpContext);

            return Ok(new { thanhCong = true, urlVnpay, maHoaDon });
        }

        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var tt = await _context.TrangThai.FirstOrDefaultAsync(t => t.TenTT == tenTrangThai);
            return tt?.MaTT ?? 0;
        }

        [HttpPost("cap-nhat-heartbeat")]
        public async Task<IActionResult> CapNhatHeartbeat([FromBody] HeartbeatModel model)
        {
            // Giữ nguyên logic cũ
            var trangThaiDangThanhToan = await LayMaTrangThaiTheoTen("Đang thanh toán");
            var lichSuHienTai = await _lsTTHDHDRepository.GetLatestByMaHDHDAndMaTTAsync(model.MaHoaDon, trangThaiDangThanhToan);

            if (lichSuHienTai == null)
            {
                lichSuHienTai = new LS_TTHDHD
                {
                    MaHDHD = model.MaHoaDon,
                    MaTT = trangThaiDangThanhToan,
                    ThoiGianThayDoi = DateTime.Now,
                    GhiChu = "Bắt đầu thanh toán VNPAY"
                };
                await _lsTTHDHDRepository.AddAsync(lichSuHienTai);
            }
            else
            {
                lichSuHienTai.ThoiGianThayDoi = DateTime.Now;
                lichSuHienTai.GhiChu = "Heartbeat – người dùng vẫn đang thanh toán VNPAY";
                await _lsTTHDHDRepository.UpdateAsync(lichSuHienTai);
            }

            return Ok(new { thanhCong = true });
        }
    }

    public class ThanhToanRequestModel
    {
        public int[] MaCanHoList { get; set; } = Array.Empty<int>();
        public string[] LoaiList { get; set; } = Array.Empty<string>();
        public int MaPT { get; set; }
        public string? TenTT { get; set; }
    }

    public class HeartbeatModel
    {
        public int MaHoaDon { get; set; }
    }
}
