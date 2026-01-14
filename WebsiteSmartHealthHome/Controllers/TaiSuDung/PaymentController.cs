//Controller/TaiSuDung/PaymentController.cs

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Services.VnPay;

namespace WebsiteSmartHealthHome.Controllers.TaiSuDung
{
    public class PaymentController : Controller
    {
        private readonly IEmailService _emailervice;
        private readonly ApplicationDbContext _context;
        private readonly IVnPayService _vnPayService;
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
       

        // Repository cần thiết
        private readonly IHD_DichVuRepository _hdDichVuRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;

        public PaymentController(
            IEmailService emailservice,
            ApplicationDbContext context,
            IVnPayService vnPayService,
            UserManager<ThongTinNguoiDung> userManager,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            IHD_DichVuRepository hdDichVuRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository)
        {
            _emailervice = emailservice;
            _context = context;
            _vnPayService = vnPayService;
            _userManager = userManager;
            _khachHangRepository = khachHangRepository;
            _hopDongRepository = hopDongRepository;
            _hdDichVuRepository = hdDichVuRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
        }

        private async Task<int> LayMaTrangThaiTheoTen(string tenTrangThai)
        {
            var tt = await _context.TrangThai.FirstOrDefaultAsync(t => t.TenTT == tenTrangThai);
            return tt?.MaTT ?? 0;
        }

        // DUY NHẤT 1 CALLBACK CHO TẤT CẢ
        [HttpGet]
        public async Task<IActionResult> PaymentCallbackVnpay()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);

            if (!response.Success || response.VnPayResponseCode != "00")
            {
                return View("PaymentResult", response);
            }

            if (!int.TryParse(response.OrderId, out int maHoaDon))
            {
                return View("PaymentResult", response);
            }

            string orderInfo = Uri.UnescapeDataString(response.OrderDescription ?? "");
            string orderType = "unknown";

            if (!string.IsNullOrEmpty(orderInfo))
            {
                string temp = "";
                bool foundPipe = false;
                for (int i = 0; i < orderInfo.Length; i++)
                {
                    char c = orderInfo[i];
                    if (c == '|')
                    {
                        foundPipe = true;
                        temp = "";
                        continue;
                    }
                    if (foundPipe)
                    {
                        if (char.IsLetterOrDigit(c) || c == '_' || c == '-')
                        {
                            temp += c;
                        }
                        else break; // Dừng ngay khi gặp khoảng trắng
                    }
                }
                if (!string.IsNullOrEmpty(temp))
                    orderType = temp;
            }

            try
            {
                switch (orderType)
                {
                    case "service_payment":
                        await XuLyThanhToanDichVu(maHoaDon, response.TransactionId);
                        return View("~/Views/HoaDonDichVu/PaymentResult.cshtml", response);

                    case "contract_payment":
                        await XuLyThanhToanHopDong(maHoaDon, response.TransactionId);
                        return View("~/Views/HoaDonHopDong/PaymentResult.cshtml", response);

                    case "buy_rent_deposit":
                        await XuLyDatCocMuaThue(maHoaDon, response.TransactionId);
                        return View("~/Views/ThanhToanMuaThueCanHo/PaymentResult.cshtml", response);

                    default:
                        return View("~/Views/Payment/PaymentResult.cshtml", response);
                }
            }
            catch (Exception ex)
            {
                // Log lỗi (nếu có Serilog, NLog...)
                return View("PaymentResult", response);
            }
        }

        // Xử lý thanh toán dịch vụ
        private async Task XuLyThanhToanDichVu(int maHoaDon, string transactionId)
        {
            var hoaDon = await _hdDichVuRepository.GetByIdAsync(maHoaDon);
            if (hoaDon == null) return;
            // Lấy khách hàng từ hóa đơn (qua hợp đồng)
            var kh = hoaDon.KhachHang;
            if (kh == null) return;

            int maTTDaThanhToan = await LayMaTrangThaiTheoTen("Đã Thanh Toán");
            var lichSu = new LS_TTHDDV
            {
                MaHDDV = maHoaDon,
                MaTT = maTTDaThanhToan,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = $"Thanh toán thành công qua VnPay - Mã GD: {transactionId}"
            };
            await _lsTTHDDVRepository.AddAsync(lichSu);
            await _emailervice.GuiEmailThanhToanDichVuThanhCongAsync(maHoaDon, kh.EmailKH);
        }

        // Xử lý thanh toán hợp đồng
        private async Task XuLyThanhToanHopDong(int maHoaDon, string transactionId)
        {
            var hoaDon = await _hdHopDongRepository.GetByIdAsync(maHoaDon);
            if (hoaDon == null) return;
            var kh = hoaDon.HopDong.KhachHang;
            if (kh == null) return;
            int maTTDaThanhToan = await LayMaTrangThaiTheoTen("Đã Thanh Toán");
            var lichSu = new LS_TTHDHD
            {
                MaHDHD = maHoaDon,
                MaTT = maTTDaThanhToan,
                ThoiGianThayDoi = DateTime.Now,
                GhiChu = $"Thanh toán thành công qua VnPay - Mã GD: {transactionId}"
            };
            await _lsTTHDHDRepository.AddAsync(lichSu);
            await _emailervice.GuiEmailThanhToanHopDongThanhCongAsync(maHoaDon, kh.EmailKH);
        }

        // Xử lý đặt cọc mua/thuê căn hộ
        private async Task XuLyDatCocMuaThue(int maHoaDon, string transactionId)
        {
            var hoaDon = await _hdHopDongRepository.GetByIdAsync(maHoaDon);
            if (hoaDon == null) return;

            // Lấy khách hàng từ hóa đơn (qua hợp đồng)
            var kh = hoaDon.HopDong?.KhachHang;
            if (kh == null) return;

            // Parse danh sách căn hộ từ GhiChu (giống cũ)
            var maCanHoList = new List<int>();
            if (!string.IsNullOrEmpty(hoaDon.GhiChu) && hoaDon.GhiChu.StartsWith("CanHoList:"))
            {
                string str = hoaDon.GhiChu["CanHoList:".Length..];
                string temp = "";
                for (int i = 0; i < str.Length; i++)
                {
                    if (str[i] == ',')
                    {
                        if (int.TryParse(temp, out int id)) maCanHoList.Add(id);
                        temp = "";
                    }
                    else if (char.IsDigit(str[i]))
                    {
                        temp += str[i];
                    }
                }
                if (int.TryParse(temp, out int last)) maCanHoList.Add(last);
            }

            int maTTDaThanhToan = await LayMaTrangThaiTheoTen("Đã Thanh Toán");

            foreach (var maCanHo in maCanHoList)
            {
                var hopDong = await _hopDongRepository.LayHopDongTuaMaKhachHangVaMaCanHoAsync(kh.MaKH, maCanHo);
                if (hopDong != null)
                {
                    hopDong.TrạngThaiHD = false; // hoặc true tùy logic của bạn
                    await _hopDongRepository.UpdateAsync(hopDong);
                }

                var lichSu = new LS_TTHDHD
                {
                    MaHDHD = maHoaDon,
                    MaTT = maTTDaThanhToan,
                    ThoiGianThayDoi = DateTime.Now,
                    GhiChu = $"Thanh toán đặt cọc thành công - Mã GD: {transactionId}"
                };
                await _lsTTHDHDRepository.AddAsync(lichSu);
            }

            // Gửi email – dùng email từ khách hàng trong hóa đơn
            if (!string.IsNullOrEmpty(kh.EmailKH))
            {
                await _emailervice.GuiEmailThanhToanHopDongThanhCongAsync(maHoaDon, kh.EmailKH);
            }
        }
    }
}
