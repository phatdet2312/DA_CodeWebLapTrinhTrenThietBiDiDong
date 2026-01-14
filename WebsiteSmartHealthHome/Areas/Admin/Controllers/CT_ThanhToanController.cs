//Areas/Admin/Controller/CT_ThanhToanController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CT_ThanhToanController : Controller
    {
        private readonly ILoaiTTHDRepository _loaiTTHDRepository;
        private readonly ICT_ThanhToanRepository _ctThanhToanRepository;
        private readonly IKyTTRepository _kyTTRepository;
        private readonly ApplicationDbContext _context;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IToaNhaRepository _toaNhaRepository;
        private readonly ITangRepository _tangRepository;
        private readonly ILS_TTHDHDRepository _lsTTHDHDRepository;
        private readonly IHD_HopDongRepository _hdHopDongRepository;
        private readonly ICT_HDHDRepository _ctHDHDRepository;
        private readonly ITrangThaiRepository _trangThaiRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IHopDongRepository _hopDongRepository;
        private readonly IPTTTRepository _pTTTRepository;

        public CT_ThanhToanController(
            ILoaiTTHDRepository loaiTTHDRepository,
            ICT_ThanhToanRepository ctThanhToanRepository,
            IKyTTRepository kyTTRepository,
            ICanHoRepository canHoRepository,
            IToaNhaRepository toaNhaRepository,
            ILS_TTHDHDRepository lsTTHDHDRepository,
            IHD_HopDongRepository hdHopDongRepository,
            ITangRepository tangRepository,
            ICT_HDHDRepository ctHDHDRepository,
            ITrangThaiRepository trangThaiRepository,
            IPTTTRepository pTTTRepository,
            IKhachHangRepository khachHangRepository,
            IHopDongRepository hopDongRepository,
            ApplicationDbContext context)
        {
            _loaiTTHDRepository = loaiTTHDRepository;
            _ctThanhToanRepository = ctThanhToanRepository;
            _kyTTRepository = kyTTRepository;
            _canHoRepository = canHoRepository;
            _toaNhaRepository = toaNhaRepository;
            _tangRepository = tangRepository;
            _trangThaiRepository = trangThaiRepository;
            _lsTTHDHDRepository = lsTTHDHDRepository;
            _hdHopDongRepository = hdHopDongRepository;
            _ctHDHDRepository = ctHDHDRepository;
            _khachHangRepository = khachHangRepository;
            _pTTTRepository = pTTTRepository;
            _hopDongRepository = hopDongRepository;
            _context = context;
        }

        // Xem chi tiết loại thanh toán hợp đồng: danh sách căn hộ đang dùng loại này
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> ChiTietThanhToanHopDong(int id)
        {
            var loaiTT = await _loaiTTHDRepository.GetByIdAsync(id);
            if (loaiTT == null) return NotFound();
            ViewBag.LoaiTTHD = loaiTT;
            ViewBag.MaLoaiTT = id;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> LayDanhSachCanHoTheoLoaiTT(int maLoaiTT)
        {
            var ctList = await _ctThanhToanRepository.GetCTThanhToanByMaLoaiTTAsync(maLoaiTT);
            if (!ctList.Any())
                return Json(new { success = true, data = new List<object>() });

            var grouped = ctList.GroupBy(ct => ct.MaCanHo).ToList();
            var result = new List<object>();

            foreach (var g in grouped)
            {
                var first = g.First();
                var kyMoiNhat = g.OrderByDescending(x => x.MaKyTT).FirstOrDefault();
                if (kyMoiNhat == null) continue;
                var chuSoHuu = await _hopDongRepository.GetChuSoHuuHienTaiAsync(first.MaCanHo);

                string tenTrangThai = "Chưa thanh toán";
                string tenPhuongThuc = "—";
                int maKHTT = 0;
                string TenKHTT = "?";
                int maHopDong = chuSoHuu?.MaHopDong ?? 0;

                var lsMoiNhat = await _lsTTHDHDRepository.GetLatestTrangThaiByCTThanhToanAsync(maLoaiTT, first.MaCanHo, kyMoiNhat.MaKyTT);
                if (lsMoiNhat != null)
                {
                    var hoaDon = await _hdHopDongRepository.GetByIdAsync(lsMoiNhat.MaHDHD);
   
                    var trangThai = await _trangThaiRepository.GetByIdAsync(lsMoiNhat.MaTT);
                    tenTrangThai = trangThai?.TenTT ?? "Không xác định";
               
                    var hopDong = await _hopDongRepository.GetByIdAsync(hoaDon.MaHopDong);

                    if (hoaDon?.MaPT != null)
                    {
                        var pttt = await _pTTTRepository.GetByIdAsync(hoaDon.MaPT);
                        // Lấy khách hàng từ HopDong
                        var khachHang = hoaDon.HopDong != null ? await _khachHangRepository.GetByIdAsync(hopDong.MaKH) : null;
                        tenPhuongThuc = pttt?.TenPT ?? "Không xác định";
                        maKHTT = khachHang?.MaKH ?? 0;
                        TenKHTT = khachHang?.TenKH ?? "?";
                    }
                }

                var danhSachKyChiTiet = new List<object>();
                foreach (var ct in g)
                {
                    string ttKy = "Chưa thanh toán";
                    string ptKy = "—";
                    int maKHTTMini = 0;
                    string TenKHTTMini = "?";

                    var lsKy = await _lsTTHDHDRepository.GetLatestTrangThaiByCTThanhToanAsync(maLoaiTT, first.MaCanHo, ct.MaKyTT);
                    if (lsKy != null)
                    {
                        var hdKy = await _hdHopDongRepository.GetByIdAsync(lsKy.MaHDHD);
                        var trangThaiKy = await _trangThaiRepository.GetByIdAsync(lsKy.MaTT);
                        ttKy = trangThaiKy?.TenTT ?? "Không xác định";

                        if (hdKy?.MaPT != null)
                        {
                            var ptttKy = await _pTTTRepository.GetByIdAsync(hdKy.MaPT);
                            var khMini = hdKy.HopDong != null ? await _khachHangRepository.GetByIdAsync(hdKy.HopDong.MaKH) : null;
                            ptKy = ptttKy?.TenPT ?? "Không xác định";
                            maKHTTMini = khMini?.MaKH ?? 0;
                            TenKHTTMini = khMini?.TenKH ?? "?";
                        }
                    }

                    danhSachKyChiTiet.Add(new
                    {
                        ct.MaKyTT,
                        TenKy = ct.kyTT?.TenKyTT ?? "Kỳ không xác định",
                        ct.Gia,
                        NgayDenHan = ct.NgayDenHan?.ToString("dd/MM/yyyy"),
                        GhiChu = ct.GhiChu ?? "",
                        TrangThaiHienThi = $"{ttKy} ({ptKy})",
                        NgayThayDoi = lsKy?.ThoiGianThayDoi.ToString("dd/MM/yyyy HH:mm") ?? null,
                        TrangThaiKy = ttKy,
                        PhuongThucKy = ptKy,
                        MaKHmini = maKHTTMini,
                        TenKHMini = TenKHTTMini
                    });
                }

                danhSachKyChiTiet = danhSachKyChiTiet.OrderBy(k => ((dynamic)k).MaKyTT).ToList();

                result.Add(new
                {
                    MaLoaiTT = maLoaiTT,
                    MaCanHo = g.Key,
                    TenCanHo = first.CanHo?.TenCanHo ?? "Không xác định",
                    TenTang = first.CanHo?.Tang?.TenTang ?? "Không xác định",
                    TenToaNha = first.CanHo?.Tang?.ToaNha?.TenToaNha ?? "Chưa có tòa",
                    NgayThanhToanMoiNhat = lsMoiNhat?.ThoiGianThayDoi.ToString("dd/MM/yyyy HH:mm"),
                    TenTrangThai = tenTrangThai,
                    TenPhuongThuc = tenPhuongThuc,
                    MaKHThanhToan = maKHTT,
                    SoHopDong = maHopDong,
                    TenKHThanhToan = TenKHTT,
                    DanhSachKy = danhSachKyChiTiet,
                    KyMoiNhat = new
                    {
                        kyMoiNhat.MaKyTT,
                        TenKy = kyMoiNhat.kyTT?.TenKyTT ?? "Không xác định",
                        Gia = kyMoiNhat.Gia,
                        NgayDenHan = kyMoiNhat.NgayDenHan?.ToString("dd/MM/yyyy")
                    }
                });
            }

            var sorted = result
                .OrderBy(x => x.GetType().GetProperty("TenToaNha")?.GetValue(x))
                .ThenBy(x => x.GetType().GetProperty("TenTang")?.GetValue(x))
                .ThenBy(x => x.GetType().GetProperty("TenCanHo")?.GetValue(x))
                .ToList();

            return Json(new { success = true, data = sorted });
        }

        [HttpGet]
        public async Task<IActionResult> LoadDuLieuModalGanKyTT(int maLoaiTT)
        {
            var toaNhas = await _toaNhaRepository.GetAllAsync();
            var kys = await _kyTTRepository.GetAllAsync();
            var result = new
            {
                toaNhas = toaNhas.Select(t => new { t.MaToaNha, t.TenToaNha }),
                kys = kys.Select(k => new { k.MaKyTT, k.TenKyTT })
            };
            return Json(result);
        }


        [HttpGet]
        public async Task<IActionResult> LayTangTheoToaNha(int maToaNha)
        {
            var tatCaTang = await _tangRepository.GetAllAsync();
            var tangTheoToa = tatCaTang
                .Where(t => t.MaToaNha == maToaNha)
                .Select(t => new { t.MaTang, t.TenTang })
                .ToList();

            return Json(tangTheoToa);
        }

        // Lọc căn hộ theo tòa + tầng
        [HttpGet]
        public async Task<IActionResult> LayCanHoTheoLoc(int? maToaNha, int? maTang)
        {
            var canhos = await _canHoRepository.LayCanHoTheoLocAsync(maToaNha, maTang);
            var result = canhos.Select(ch => new
            {
                ch.MaCanHo,
                ch.TenCanHo,
                TenTang = ch.Tang.TenTang,
                TenToaNha = ch.Tang.ToaNha?.TenToaNha ?? "Chưa có"
            });
            return Json(result);
        }

       

        [HttpPost]
        public async Task<IActionResult> GanKyTTHangLoat(int maLoaiTT, int maKyTT, long? gia, DateTime? ngayDenHan, string ghiChu, List<int> danhSachCanHo)
        {
            if (!danhSachCanHo.Any())
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ." });

            var danhSachCT = new List<CT_ThanhToan>();
            foreach (var maCanHo in danhSachCanHo)
            {
                danhSachCT.Add(new CT_ThanhToan
                {
                    MaCanHo = maCanHo,
                    MaLoaiTT = maLoaiTT,
                    MaKyTT = maKyTT,
                    Gia = gia ?? 0,
                    NgayDenHan = ngayDenHan,
                    GhiChu = ghiChu
                });
            }

            await _ctThanhToanRepository.GanKyTTChoNhieuCanHoAsync(danhSachCT);
            return Json(new { success = true, message = $"Đã gán kỳ thành công cho {danhSachCanHo.Count} căn hộ!" });
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatKyTTHopDong(int maCanHo, int maLoaiTT, int maKyTT, long gia, DateTime? ngayDenHan, string ghiChu = null)
        {
            var ct = await _ctThanhToanRepository.GetByIdAsync(maLoaiTT, maCanHo, maKyTT);
            if (ct == null) return Json(new { success = false, message = "Không tìm thấy!" });

            ct.Gia = gia;
            ct.NgayDenHan = ngayDenHan;
            ct.GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();

            await _ctThanhToanRepository.CapNhatCT_ThanhToanAsync(ct);
            return Json(new { success = true, ngayDenHanMoi = ngayDenHan?.ToString("dd/MM/yyyy") });
        }

        [HttpGet]
        public async Task<IActionResult> LayDanhSachKyTT()
        {
            var kys = await _kyTTRepository.GetAllAsync();
            var result = kys.Select(k => new { k.MaKyTT, k.TenKyTT }).OrderBy(k => k.MaKyTT);
            return Json(new { success = true, data = result });
        }

        [HttpPost]
        public async Task<IActionResult> ThemKyTTMoi(string tenKyTT)
        {
            if (string.IsNullOrWhiteSpace(tenKyTT))
                return Json(new { success = false, message = "Tên kỳ không được để trống!" });

            var kyMoi = new KyTT { TenKyTT = tenKyTT.Trim() };
            var ky = await _kyTTRepository.ThemKyTTMoiAsync(kyMoi);
            return Json(new { success = true, message = $"Đã tạo kỳ mới: {ky.TenKyTT}", maKyTT = ky.MaKyTT, tenKyTT = ky.TenKyTT });
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatKyTT(int maKyTT, string tenKyTT)
        {
            if (string.IsNullOrWhiteSpace(tenKyTT))
                return Json(new { success = false, message = "Tên kỳ không được để trống!" });

            var ky = await _kyTTRepository.GetByIdAsync(maKyTT);
            if (ky == null) return Json(new { success = false, message = "Không tìm thấy kỳ!" });

            ky.TenKyTT = tenKyTT.Trim();
            await _kyTTRepository.CapNhatKyTTAsync(ky);
            return Json(new { success = true, message = $"Đã đổi tên kỳ thành: {ky.TenKyTT}", tenKyTT = ky.TenKyTT });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KiemTraKyTTCoTheXoa(int maKyTT)
        {
            var coSuDung = await _kyTTRepository.KyTTCoDuocSuDungAsync(maKyTT);
            return Json(new { success = true, coSuDung });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaKyTT(int maKyTT)
        {
            var coSuDung = await _kyTTRepository.KyTTCoDuocSuDungAsync(maKyTT);
            if (coSuDung)
                return Json(new { success = false, message = "Không thể xóa kỳ này vì đã có căn hộ sử dụng!" });

            var ky = await _kyTTRepository.GetByIdAsync(maKyTT);
            if (ky == null) return Json(new { success = false, message = "Không tìm thấy kỳ!" });

            await _kyTTRepository.XoaKyTTAsync(maKyTT);
            return Json(new { success = true, message = $"Đã xóa kỳ \"{ky.TenKyTT}\" thành công!" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KiemTraCTCoTheXoa(int maCanHo, int maLoaiTT, int maKyTT)
        {
            var coSuDung = await _ctThanhToanRepository.CoTrongHoaDonHopDongAsync(maLoaiTT, maCanHo, maKyTT);
            return Json(new { success = true, coSuDung });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaCTThanhToan(int maCanHo, int maLoaiTT, int maKyTT)
        {
            var coSuDung = await _ctThanhToanRepository.CoTrongHoaDonHopDongAsync(maLoaiTT, maCanHo, maKyTT);
            if (coSuDung)
                return Json(new { success = false, message = "Không thể xóa vì đã có hóa đơn hợp đồng!" });

            var ct = await _ctThanhToanRepository.GetByIdAsync(maLoaiTT, maCanHo, maKyTT);
            if (ct == null) return Json(new { success = false, message = "Không tìm thấy bản ghi!" });

            await _ctThanhToanRepository.XoaCT_ThanhToanAsync(ct);
            return Json(new { success = true, message = "Đã xóa loại thanh toán khỏi căn hộ thành công!" });
        }

        [HttpGet]
        public async Task<IActionResult> LayChiTietThanhToanCTThanhToan(int maLoaiTT, int maCanHo, int maKyTT)
        {
            var chiTietHoaDon = await _ctHDHDRepository.GetByCTThanhToanAsync(maLoaiTT, maCanHo, maKyTT);
            if (!chiTietHoaDon.Any())
            {
                return Json(new { success = true, daThanhToan = false, message = "Chưa có thanh toán nào cho kỳ này." });
            }

            var maHDHDList = chiTietHoaDon.Select(ct => ct.MaHDHD).Distinct().ToList();
            var hoaDons = await _hdHopDongRepository.GetByMaHDHDListAsync(maHDHDList);
            var result = new List<object>();

            foreach (var hd in hoaDons)
            {
                var lichSu = await _lsTTHDHDRepository.GetByMaHDHDAsync(hd.MaHDHD);
                var trangThaiMoiNhat = lichSu.OrderByDescending(ls => ls.ThoiGianThayDoi).FirstOrDefault();

                result.Add(new
                {
                    maHDHD = hd.MaHDHD,
                    ngayThanhToan = hd.NgayThanhToan.ToString("dd/MM/yyyy HH:mm"),
                    phuongThuc = hd.PTTT?.TenPT ?? "Chưa xác định",
                    tongTien = chiTietHoaDon.Where(ct => ct.MaHDHD == hd.MaHDHD).Sum(ct => ct.DonGia),
                    trangThai = trangThaiMoiNhat?.TrangThai?.TenTT ?? "Không xác định",
                    trangThaiMau = trangThaiMoiNhat?.TrangThai?.MaTT == 6 ? "success" : "warning",
                    lichSu = lichSu.OrderByDescending(ls => ls.ThoiGianThayDoi).Select(ls => new
                    {
                        thoiGian = ls.ThoiGianThayDoi.ToString("dd/MM/yyyy HH:mm"),
                        trangThai = ls.TrangThai?.TenTT,
                        ghiChu = ls.GhiChu ?? ""
                    }).ToList()
                });
            }

            return Json(new { success = true, daThanhToan = true, hoaDons = result });
        }
    }
}
