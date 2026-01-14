using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;
using WebsiteSmartHealthHome.Repositories.QLGmailThongBao;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLSucKhoe;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Services.Hubs;


namespace WebsiteSmartHealthHome.Services.GuiEmailTHongBao
{
    public class EmailService : IEmailService
    {
        private readonly IHD_DichVuRepository _hdDichVuRepository;
        private readonly ICT_HDDVRepository _ctHddvRepository;
        private readonly ITBGmailHDDVRepository _tBGmailHDDVRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;

        private readonly IHD_HopDongRepository _hDHopDongRepository;
        private readonly ICT_HDHDRepository _cT_HDHDRepository;
        private readonly ITB_GmailHDHDRepository _tB_GmailHDDVRepository;
        private readonly ILS_TTHDHDRepository _lS_TTHDHDRepository;

        private readonly IEmailSender _emailSender;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IGmailThongBaoRepository _gmailThongBaoRepository;
        private readonly IHubContext<ThongBaoSucKhoeHub> _hubContext;
        private readonly IChiSoSucKhoeRepository _chiSoSucKhoeRepository;
        private readonly ITBGmailSucKhoeRepository _tBGmailSucKhoeRepository;
        private readonly string _baseUrl;

        public EmailService(
            IHD_DichVuRepository hdDichVuRepository,
            ICT_HDDVRepository ctHddvRepository,
            ITBGmailHDDVRepository tBGmailHDDVRepository,
            ILS_TTHDDVRepository lsTTHDDVRepository,
            IHD_HopDongRepository hD_HopDongRepository,
            ICT_HDHDRepository cT_HDHDRepository,
            ITB_GmailHDHDRepository tB_GmailHDHDRepository,
            ILS_TTHDHDRepository lS_TTHDHDRepository,
            IEmailSender emailSender,
            IKhachHangRepository khachHangRepository,
            IGmailThongBaoRepository gmailThongBaoRepository,
            ITBGmailSucKhoeRepository tBGmailSucKhoeRepository,
            IChiSoSucKhoeRepository chiSoSucKhoeRepository,
            IHubContext<ThongBaoSucKhoeHub> hubContext,
            IConfiguration configuration)
        {

            _hdDichVuRepository = hdDichVuRepository;
            _ctHddvRepository = ctHddvRepository;
            _tBGmailHDDVRepository = tBGmailHDDVRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;

            _hDHopDongRepository = hD_HopDongRepository;
            _cT_HDHDRepository = cT_HDHDRepository;
            _tB_GmailHDDVRepository = tB_GmailHDHDRepository;
            _lS_TTHDHDRepository = lS_TTHDHDRepository;

            _emailSender = emailSender;
            _khachHangRepository = khachHangRepository;
            _gmailThongBaoRepository = gmailThongBaoRepository;
            _hubContext = hubContext;
            _chiSoSucKhoeRepository = chiSoSucKhoeRepository;
            _tBGmailSucKhoeRepository = tBGmailSucKhoeRepository;
            _baseUrl = configuration["BaseUrl"] ?? "http://localhost:5143";
        }

        // Đọc và thay thế nội dung template
        private async Task<string> TaoNoiDungEmailTuTemplateAsync(string tenTemplate, Dictionary<string, string> duLieu)
        {
            var duongDanTemplate = Path.Combine("wwwroot", "email_templates", $"{tenTemplate}.html");
            if (!File.Exists(duongDanTemplate))
            {
                return "<p>Template không tồn tại.</p>";
            }

            var noiDungTemplate = await File.ReadAllTextAsync(duongDanTemplate);
            var noiDungHtml = noiDungTemplate;

            for (int i = 0; i < duLieu.Count; i++)
            {
                var item = duLieu.ElementAt(i);
                noiDungHtml = noiDungHtml.Replace($"{{{{{item.Key}}}}}", item.Value);
            }

            return noiDungHtml;
        }

        public async Task GuiEmailThanhToanDichVuThanhCongAsync(int maHDDV, string emailKhachHang)
        {
            

            var hoaDon = await _hdDichVuRepository.GetByIdAsync(maHDDV);
            if (hoaDon == null)
            {
                Console.WriteLine("[DEBUG] LỖI: Không tìm thấy hóa đơn với MaHDDV = " + maHDDV);
                return;
            }

            if (hoaDon.KhachHang == null)
            {
                Console.WriteLine("[DEBUG] LỖI: KhachHang = null (có thể chưa Include)");
                return;
            }

            // Kiểm tra repo có null không
            if (_tBGmailHDDVRepository == null)
            {
                Console.WriteLine("[DEBUG] LỖI CHẾT NGƯỜI: _tBGmailHDDVRepository = null → Chưa inject DI!");
            }
            else
            {
                Console.WriteLine("[DEBUG] _tBGmailHDDVRepository đã được inject → OK");
            }
            var khachHang = hoaDon.KhachHang;

            // Tạo bảng chi tiết dịch vụ
            string chiTietHTML = "";
            if (hoaDon.CT_HDDVs != null)
            {
                foreach (var ct in hoaDon.CT_HDDVs)
                {
                    var tenDV = ct.CT_DichVu?.DichVu?.TenDV ?? "Dịch vụ";
                    var tenKy = ct.CT_DichVu?.ky?.TenKy ?? "Không xác định";
                    var canHo = ct.CT_DichVu?.CanHo?.TenCanHo ?? "Không xác định";
                    var tang = $"{ct.CT_DichVu?.CanHo?.Tang?.ToaNha?.TenToaNha ?? ""} - {ct.CT_DichVu?.CanHo?.Tang?.TenTang ?? ""}";
                    var donGia = ct.DonGia.ToString("N0");

                    chiTietHTML += $@"
                <tr>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{tenDV}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{tenKy}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{canHo}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{tang}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee; text-align: right;"">{donGia} ₫</td>
                </tr>";
                }
            }
            var lichSuMoiNhat = await _lsTTHDDVRepository.GetLatestByMaHDDVAsync(maHDDV);
            string trangThaiHienTai = lichSuMoiNhat?.TrangThai?.TenTT ?? "Chưa xác định";
            var duLieu = new Dictionary<string, string>
    {
        { "TenKH", khachHang.TenKH ?? "Khách hàng" },
        { "MaHDDV", maHDDV.ToString() },
        { "NgayThanhToan", hoaDon.NgayThanhToan.ToString("dd/MM/yyyy HH:mm") },
        { "PhuongThuc", hoaDon.PTTT?.TenPT ?? "Không xác định" },
        { "TongTien", hoaDon.CT_HDDVs?.Sum(ct => ct.DonGia).ToString("N0") ?? "0" },
        { "ChiTietDichVu", chiTietHTML },
        { "TrangThaiHienTai", trangThaiHienTai } // ← THÊM DÒNG NÀY
    };

            var noiDungHtml = await TaoNoiDungEmailTuTemplateAsync("ThanhToanDichVuThanhCong", duLieu);

            // Lưu lịch sử gửi mail
            var latestLichSu = await _lsTTHDDVRepository.GetLatestByMaHDDVAsync(maHDDV);
            var thongBao = new TBGmailHDDV
            {
                MaLS = latestLichSu?.MaLS ?? 0,
                NoiDung = noiDungHtml,
                ThoiGianGui = DateTime.Now
            };

            try
            {
                await _emailSender.SendEmailAsync(emailKhachHang, $"Thanh toán dịch vụ thành công - Hóa đơn #{maHDDV}", noiDungHtml);
                await _tBGmailHDDVRepository.ThemThongBaoAsync(thongBao); // ← DÙNG REPO MỚI
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email thanh toán dịch vụ: {ex.Message}");
            }
        }


        // Trong EmailService.cs
        public async Task GuiEmailThanhToanHopDongThanhCongAsync(int maHDHD, string emailKhachHang)
        {
            var hoaDon = await _hDHopDongRepository.GetByIdAsync(maHDHD);
            if (hoaDon == null || hoaDon.HopDong?.KhachHang == null) return;

            var khachHang = hoaDon.HopDong.KhachHang;

            // Tạo chi tiết thanh toán
            string chiTietHTML = "";
            if (hoaDon.CT_HDHDs != null)
            {
                foreach (var ct in hoaDon.CT_HDHDs)
                {
                    var tenLoai = ct.CT_ThanhToan?.LoaiTTHD?.TenLoaiTT ?? "Khoản thanh toán";
                    var ky = ct.CT_ThanhToan?.kyTT?.TenKyTT ?? "Không xác định";
                    var canHo = ct.CT_ThanhToan?.CanHo?.TenCanHo ?? "Không xác định";
                    var viTri = $"{ct.CT_ThanhToan?.CanHo?.Tang?.ToaNha?.TenToaNha ?? ""} - {ct.CT_ThanhToan?.CanHo?.Tang?.TenTang ?? ""}";
                    var donGia = ct.DonGia.ToString("N0");

                    chiTietHTML += $@"
                <tr>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{tenLoai}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{ky}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{canHo}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee;"">{viTri}</td>
                    <td style=""padding: 12px; border-bottom: 1px solid #eee; text-align: right;"">{donGia} ₫</td>
                </tr>";
                }
            }

            // Lấy trạng thái mới nhất
            var lichSuMoiNhat = await _lS_TTHDHDRepository.GetLatestByMaHDHDAsync(maHDHD);
            string trangThaiHienTai = lichSuMoiNhat?.TrangThai?.TenTT ?? "Chưa xác định";

            var duLieu = new Dictionary<string, string>
    {
        { "TenKH", khachHang.TenKH ?? "Khách hàng" },
        { "MaHDHD", maHDHD.ToString() },
        { "NgayThanhToan", hoaDon.NgayThanhToan.ToString("dd/MM/yyyy HH:mm") },
        { "PhuongThuc", hoaDon.PTTT?.TenPT ?? "Không xác định" },
        { "TongTien", hoaDon.CT_HDHDs?.Sum(ct => ct.DonGia).ToString("N0") ?? "0" },
        { "ChiTietThanhToan", chiTietHTML },
        { "TrangThaiHienTai", trangThaiHienTai }
    };

            var noiDungHtml = await TaoNoiDungEmailTuTemplateAsync("ThanhToanHopDongThanhCong", duLieu);

            // Lưu lịch sử email
            var latestLichSu = await _lS_TTHDHDRepository.GetLatestByMaHDHDAsync(maHDHD);
            var thongBao = new TB_GmailHDHD
            {
                MaLS = latestLichSu?.MaLS ?? 0,
                NoiDung = noiDungHtml,
                ThoiGianGui = DateTime.Now
            };

            try
            {
                await _emailSender.SendEmailAsync(emailKhachHang, $"Thanh toán hợp đồng thành công - Hóa đơn #{maHDHD}", noiDungHtml);
                await _tB_GmailHDDVRepository.ThemThongBaoAsync(thongBao);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email thanh toán hợp đồng: {ex.Message}");
            }
        }

        public async Task GuiEmailCanhBaoSucKhoeAsync(int  maSucKhoe, string emailNguoiNhan, string tenKH, List<string> chiSoBatThuong, DateTime thoiGianDo, string loiKhuyen = null)
        {
            if (string.IsNullOrEmpty(emailNguoiNhan))
                return;

            var chiTietHTML = "";
            foreach (var chiSo in chiSoBatThuong)
            {
                chiTietHTML += $"<div class=\"info-item\"><span class=\"info-label\">• {chiSo}</span></div>";
            }

            var duLieu = new Dictionary<string, string>
    {
        { "TenKH", tenKH },
        { "ThoiGianDo", thoiGianDo.ToString("dd/MM/yyyy HH:mm:ss") },
        { "ChiTietChiSo", chiTietHTML },
        { "LoiKhuyen", loiKhuyen ?? "Hãy nghỉ ngơi, uống nước và theo dõi thêm. Liên hệ bác sĩ nếu tình trạng kéo dài." }
    };

            var noiDungHtml = await TaoNoiDungEmailTuTemplateAsync("CanhBaoSucKhoe", duLieu);

            try
            {
                await _emailSender.SendEmailAsync(
                    emailNguoiNhan,
                    "CẢNH BÁO KHẨN: Chỉ số sức khỏe bất thường!",
                    noiDungHtml
                );

                // Lưu lịch sử gửi
                var thongBao = new TBGmailSucKhoe
                {
                    MaSucKhoe = maSucKhoe,
                    NoiDung = noiDungHtml,
                    ThoiGianGui = DateTime.Now
                };
                await _tBGmailSucKhoeRepository.ThemThongBaoAsync(thongBao);

                await _hubContext.Clients.Group($"User_{2}")
    .SendAsync("NhanThongBaoMoi", new
    {
        maTB = thongBao.MaTB,
        loai = "CẢNH BÁO",
        tieuDe = "Cảnh báo sức khỏe khẩn cấp!",
        noiDung = "Bạn có chỉ số sức khỏe bất thường. Vui lòng kiểm tra ngay!"
    });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Lỗi gửi email cảnh báo sức khỏe] {emailNguoiNhan}: {ex.Message}");
            }
        }

        public async Task GuiEmailNhacNhoDoSucKhoeAsync(int maSucKhoe, string emailNguoiNhan, string tenKH, string thoiGianChuaDo = "một thời gian")
        {
            if (string.IsNullOrEmpty(emailNguoiNhan)) return;

            var duLieu = new Dictionary<string, string>
    {
        { "TenKH", tenKH },
        { "ThoiGianChuaDo", thoiGianChuaDo }
    };

            var noiDungHtml = await TaoNoiDungEmailTuTemplateAsync("NhacNhoDoSucKhoe", duLieu);

            try
            {
                await _emailSender.SendEmailAsync(
                    emailNguoiNhan,
                    "Nhắc nhở: Đã lâu bạn chưa đo sức khỏe",
                    noiDungHtml
                );

                var thongBao = new TBGmailSucKhoe
                {
                    MaSucKhoe = maSucKhoe,
                    NoiDung = noiDungHtml,
                    ThoiGianGui = DateTime.Now
                };
                await _tBGmailSucKhoeRepository.ThemThongBaoAsync(thongBao);

                await _hubContext.Clients.Group($"User_{2}")
    .SendAsync("NhanThongBaoMoi", new
    {
        maTB = thongBao.MaTB,
        loai = "NHẮC NHỞ",
        tieuDe = "Nhắc nhở đo sức khỏe",
        noiDung = "Đã lâu bạn chưa đo sức khỏe. Hãy đo ngay hôm nay!"
    });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Lỗi gửi email nhắc nhở] {emailNguoiNhan}: {ex.Message}");
            }
        }


        // Gửi email chung
        public async Task GuiEmailAsync(string emailNguoiNhan, string tieuDe, string noiDungHtml)
        {
            try
            {
                await _emailSender.SendEmailAsync(emailNguoiNhan, tieuDe, noiDungHtml);

                var thongBao = new GmailThongBao
                {
                    MaLS = 0,
                    NoiDung = noiDungHtml,
                    ThoiGianGui = DateTime.Now
                };
                await _gmailThongBaoRepository.ThemThongBaoAsync(thongBao);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi email: {ex.Message}");
            }
        }

      
    }
}
