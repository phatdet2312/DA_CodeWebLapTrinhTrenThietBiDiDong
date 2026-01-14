//Areas/Admin/Controller/CT_DichVuController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Migrations;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyTrangThai;
using WebsiteSmartHealthHome.Models.VaiTro;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;

namespace WebsiteSmartHealthHome.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CT_DichVuController : Controller
    {
        private readonly IDichVuRepository _dichVuRepository;
        private readonly ICT_DichVuRepository _ctDichVuRepository;
        private readonly IKyRepository _kyRepository;
        private readonly ApplicationDbContext _context;
        private readonly ICanHoRepository _canHoRepository;
        private readonly IToaNhaRepository _toaNhaRepository;
        private readonly ITangRepository _tangRepository;
        private readonly ILS_TTHDDVRepository _lsTTHDDVRepository;
        private readonly IHD_DichVuRepository _hdDichVuRepository;
        private readonly ICT_HDDVRepository _cT_HDDVRepository;
        private readonly ITrangThaiRepository _trangThaiRepository;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly IPTTTRepository _pTTTRepository;

        public CT_DichVuController(IDichVuRepository dichVuRepository,
              ICT_DichVuRepository ctDichVuRepository,
              IKyRepository kyRepository,
              ICanHoRepository canHoRepository,
              IToaNhaRepository toaNhaRepository,
              ILS_TTHDDVRepository lsTTHDDVRepository,
              IHD_DichVuRepository hdDichVuRepository,
              ITangRepository tangRepository,
              ICT_HDDVRepository cT_HDDVRepository,
              ITrangThaiRepository trangThaiRepository,
              IPTTTRepository pTTTRepository,
              IKhachHangRepository khachHangRepository,
              ApplicationDbContext context)
        {
            _dichVuRepository = dichVuRepository;
            _ctDichVuRepository = ctDichVuRepository;
            _kyRepository = kyRepository;
            _canHoRepository = canHoRepository;
            _toaNhaRepository = toaNhaRepository;
            _tangRepository = tangRepository;
            _trangThaiRepository = trangThaiRepository;
            _lsTTHDDVRepository = lsTTHDDVRepository;
            _hdDichVuRepository = hdDichVuRepository;
            _cT_HDDVRepository = cT_HDDVRepository;
            _khachHangRepository = khachHangRepository;
            _pTTTRepository = pTTTRepository;
            _context = context;
        }

        // Xem chi tiết dịch vụ: danh sách căn hộ đang dùng dịch vụ này
        [Authorize(Roles = SD.Role_Admin + "," + SD.Role_Employee)]
        public async Task<IActionResult> ChiTietDichVu(int id)
        {
            var dichVu = await _dichVuRepository.GetByIdAsync(id);
            if (dichVu == null) return NotFound();

            ViewBag.DichVu = dichVu;
            ViewBag.MaDV = id; // Để JS gọi AJAX
            return View();
        }



        [HttpGet]
        public async Task<IActionResult> LayDanhSachCanHoTheoDichVu(int maDV)
        {
            var ctList = await _ctDichVuRepository.GetCTDichVuByMaDVAsync(maDV);
            if (!ctList.Any())
                return Json(new { success = true, data = new List<object>() });

            var grouped = ctList.GroupBy(ct => ct.MaCanHo).ToList();
            var result = new List<object>();

            foreach (var g in grouped)
            {
                var first = g.First();
                var kyMoiNhat = g.OrderByDescending(x => x.MaKy).FirstOrDefault();
                if (kyMoiNhat == null) continue;

                // === Lấy trạng thái mới nhất cho kỳ mới nhất (dùng cho cột ngoài) ===
                string tenTrangThai = "Chưa thanh toán";
                string tenPhuongThuc = "—";
                int maKHTT = 0;
                string TenKHTT = "?";
               
                var lsMoiNhat = await _lsTTHDDVRepository.GetLatestTrangThaiByCTDichVuAsync(maDV, first.MaCanHo, kyMoiNhat.MaKy);
                if (lsMoiNhat != null)
                {
                    var hoaDon = await _hdDichVuRepository.GetByIdAsync(lsMoiNhat.MaHDDV);
                    var trangThai = await _trangThaiRepository.GetByIdAsync(lsMoiNhat.MaTT);
                    tenTrangThai = trangThai?.TenTT ?? "Không xác định";

                    if (hoaDon?.MaPT != null)
                    {
                        var pttt = await _pTTTRepository.GetByIdAsync(hoaDon.MaPT);
                        var khachhang = await _khachHangRepository.GetByIdAsync(hoaDon.MaKH);
                        tenPhuongThuc = pttt?.TenPT ?? "Không xác định";
                        maKHTT = khachhang.MaKH;
                        TenKHTT = khachhang?.TenKH ?? "?";
                    }
                }

                // === Lấy trạng thái + phương thức cho TẤT CẢ các kỳ (dùng trong chi tiết sổ ra) ===
                var danhSachKyChiTiet = new List<object>();

                foreach (var ct in g)
                {
                    string ttKy = "Chưa thanh toán";
                    string ptKy = "—";
                    int maKHTTMini = 0;
                    string TenKHTTMini = "?";
                    var lsKy = await _lsTTHDDVRepository.GetLatestTrangThaiByCTDichVuAsync(maDV, first.MaCanHo, ct.MaKy);
                    if (lsKy != null)
                    {
                        var hdKy = await _hdDichVuRepository.GetByIdAsync(lsKy.MaHDDV);
                        var trangThaiKy = await _trangThaiRepository.GetByIdAsync(lsKy.MaTT);
                        ttKy = trangThaiKy?.TenTT ?? "Không xác định";

                        if (hdKy?.MaPT != null)
                        {
                            var ptttKy = await _pTTTRepository.GetByIdAsync(hdKy.MaPT);
                            var khachhang = await _khachHangRepository.GetByIdAsync(hdKy.MaKH);
                            ptKy = ptttKy?.TenPT ?? "Không xác định";
                            maKHTTMini = khachhang.MaKH;
                            TenKHTTMini = khachhang?.TenKH ?? "?";
                        }
                    }

                    danhSachKyChiTiet.Add(new
                    {
                        ct.MaKy,
                        TenKy = ct.ky?.TenKy ?? "Kỳ không xác định",
                        ct.Gia,
                        NgayDenHan = ct.NgayDenHan?.ToString("dd/MM/yyyy"),
                        GhiChu = ct.GhiChu ?? "",
                        TrangThaiHienThi = $"{ttKy} ({ptKy})",
                        NgayThayDoi = lsKy?.ThoiGianThayDoi.ToString("dd/MM/yyyy HH:mm") ?? null,
                        TrangThaiKy = ttKy,
                        PhuongThucKy = ptKy,
                        MaKHmini = maKHTTMini,
                        TenKHMini = TenKHTTMini,
                        UrlAnh = ct.urlAnh
                    });
                }

                // Sắp xếp kỳ theo MaKy tăng dần
                danhSachKyChiTiet = danhSachKyChiTiet
                    .OrderBy(k => ((dynamic)k).MaKy)
                    .ToList();

                result.Add(new
                {
                    MaDV = maDV,
                    MaCanHo = g.Key,
                    TenCanHo = first.CanHo?.TenCanHo ?? "Không xác định",
                    TenTang = first.CanHo?.Tang?.TenTang ?? "Không xác định",
                    TenToaNha = first.CanHo?.Tang?.ToaNha?.TenToaNha ?? "Chưa có tòa",
                    NgayThanhToanMoiNhat = lsMoiNhat?.ThoiGianThayDoi.ToString("dd/MM/yyyy HH:mm"),
                    TenTrangThai = tenTrangThai,
                    TenPhuongThuc = tenPhuongThuc,

                    MaKHThanhToan = maKHTT,
                    TenKHThanhToan = TenKHTT,

                    DanhSachKy = danhSachKyChiTiet,
                    KyMoiNhat = new
                    {
                        kyMoiNhat.MaKy,
                        TenKy = kyMoiNhat.ky?.TenKy ?? "Không xác định",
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





        // Load dữ liệu modal
        [HttpGet]
        public async Task<IActionResult> LoadDuLieuModalGanKy(int maDV)
        {
            var toaNhas = await _toaNhaRepository.GetAllAsync();
            var kys = await _kyRepository.GetAllAsync();

            var result = new
            {
                toaNhas = toaNhas.Select(t => new { t.MaToaNha, t.TenToaNha }),
                kys = kys.Select(k => new { k.MaKy, k.TenKy })
            };

            return Json(result);
        }

        // Lọc tầng theo tòa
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

        // Gán kỳ hàng loạt
        [HttpPost]
        public async Task<IActionResult> GanKyHangLoat(
            int maDV,
            int maKy,
            List<int> danhSachCanHo,
            List<long> giaList,                    // Giá riêng hoặc chung
            List<string> ngayDenHanList,           // Ngày riêng hoặc chung (string từ input date)
            List<string> ghiChuList,               // Ghi chú (hiện chỉ dùng chung)
            List<int> maCanHoAnh,                  // Căn hộ có ảnh
            List<IFormFile> anhMinhChung)          // Ảnh
        {
            if (!danhSachCanHo?.Any() ?? true)
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một căn hộ." });

            var danhSachCT = new List<CT_DichVu>();
            int anhIndex = 0;

            for (int i = 0; i < danhSachCanHo.Count; i++)
            {
                var maCanHo = danhSachCanHo[i];
                var gia = giaList[i];
                var ngayStr = ngayDenHanList[i];
                var ghiChu = ghiChuList[i];

                var ct = new CT_DichVu
                {
                    MaCanHo = maCanHo,
                    MaDV = maDV,
                    MaKy = maKy,
                    Gia = gia,
                    NgayDenHan = string.IsNullOrEmpty(ngayStr) ? (DateTime?)null : DateTime.Parse(ngayStr),
                    GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
                };

                // Xử lý ảnh
                if (maCanHoAnh != null && maCanHoAnh.Contains(maCanHo) &&
                    anhMinhChung != null && anhIndex < anhMinhChung.Count &&
                    anhMinhChung[anhIndex] != null && anhMinhChung[anhIndex].Length > 0)
                {
                    var file = anhMinhChung[anhIndex];
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var savePath = Path.Combine("wwwroot/images/anhminhchung", fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    ct.urlAnh = "/images/anhminhchung/" + fileName;
                    anhIndex++;
                }

                danhSachCT.Add(ct);
            }

            await _ctDichVuRepository.GanKyChoNhieuCanHoAsync(danhSachCT);
            return Json(new { success = true, message = $"Đã gán kỳ thành công cho {danhSachCanHo.Count} căn hộ!" });
        }


        [HttpPost]
        public async Task<IActionResult> CapNhatKyDichVu(int maCanHo, int maDV, int maKy, long gia, DateTime? ngayDenHan, string ghiChu = null)
        {
            var ct = await _ctDichVuRepository.GetByIdAsync(maDV, maCanHo, maKy);
            if (ct == null) return Json(new { success = false, message = "Không tìm thấy!" });

            ct.Gia = gia;
            ct.NgayDenHan = ngayDenHan;
            ct.GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim();

            await _ctDichVuRepository.CapNhatCT_DichVuAsync(ct);

            return Json(new
            {
                success = true,
                ngayDenHanMoi = ngayDenHan?.ToString("dd/MM/yyyy")
            });
        }

        // Lấy tất cả kỳ để hiển thị ở header
        [HttpGet]
        public async Task<IActionResult> LayDanhSachKy()
        {
            var kys = await _kyRepository.GetAllAsync();
            var result = kys.Select(k => new
            {
                k.MaKy,
                k.TenKy
            }).OrderBy(k => k.MaKy);

            return Json(new { success = true, data = result });
        }


        [HttpPost]
        public async Task<IActionResult> ThemKyMoi(string tenKy)
        {
            if (string.IsNullOrWhiteSpace(tenKy))
                return Json(new { success = false, message = "Tên kỳ không được để trống!" });

            var kyMoi = new Ky { TenKy = tenKy.Trim() };
            var ky = await _kyRepository.ThemKyMoiAsync(kyMoi);
            return Json(new
            {
                success = true,
                message = $"Đã tạo kỳ mới: {ky.TenKy}",
                maKy = ky.MaKy,
                tenKy = ky.TenKy
            });
        }

        [HttpPost]
        public async Task<IActionResult> CapNhatKy(int maKy, string tenKy)
        {
            if (string.IsNullOrWhiteSpace(tenKy))
                return Json(new { success = false, message = "Tên kỳ không được để trống!" });

            var ky = await _kyRepository.GetByIdAsync(maKy);
            if (ky == null)
                return Json(new { success = false, message = "Không tìm thấy kỳ!" });

            ky.TenKy = tenKy.Trim();
            await _kyRepository.CapNhatKyAsync(ky);
            return Json(new { success = true, message = $"Đã đổi tên kỳ thành: {ky.TenKy}", tenKy = ky.TenKy });
        }


        // Kiểm tra kỳ có đang được dùng không
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KiemTraKyCoTheXoaKy(int maKy)
        {
            var coSuDung = await _kyRepository.KyCoDuocSuDungAsync(maKy);
            return Json(new { success = true, coSuDung });
        }

        // Xoá kỳ – CHUẨN REPOSITORY, SẠCH SẼ, DỄ BẢO TRÌ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaKy(int maKy)
        {
            var coSuDung = await _kyRepository.KyCoDuocSuDungAsync(maKy);
            if (coSuDung)
                return Json(new { success = false, message = "Không thể xóa kỳ này vì đã có căn hộ sử dụng!" });

            var ky = await _kyRepository.GetByIdAsync(maKy);
            if (ky == null)
                return Json(new { success = false, message = "Không tìm thấy kỳ!" });

            await _kyRepository.XoaKyAsync(maKy);
            return Json(new { success = true, message = $"Đã xóa kỳ \"{ky.TenKy}\" thành công!" });
        }


        // Kiểm tra CT_DichVu có được dùng trong hóa đơn không
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KiemTraCTCoTheXoa(int maCanHo, int maDV, int maKy)
        {
            var coSuDung = await _ctDichVuRepository.CoTrongHoaDonDichVuAsync(maDV, maCanHo, maKy);
            return Json(new { success = true, coSuDung });
        }

        // Xóa CT_DichVu – DÙNG REPOSITORY, SẠCH SẼ, DỄ BẢO TRÌ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaCTDichVu(int maCanHo, int maDV, int maKy)
        {
            var coSuDung = await _ctDichVuRepository.CoTrongHoaDonDichVuAsync(maDV, maCanHo,  maKy);
            if (coSuDung)
                return Json(new { success = false, message = "Không thể xóa vì đã có hóa đơn dịch vụ!" });

            var ct = await _ctDichVuRepository.GetByIdAsync(maDV, maCanHo, maKy);
            if (ct == null)
                return Json(new { success = false, message = "Không tìm thấy bản ghi dịch vụ!" });

            await _ctDichVuRepository.XoaCT_DichVuAsync(ct);
            return Json(new { success = true, message = "Đã xóa dịch vụ khỏi căn hộ thành công!" });
        }

        // GET: Lấy tất cả hóa đơn liên quan đến 1 CT_DichVu cụ thể (maDV + maCanHo + maKy)
        [HttpGet]
        public async Task<IActionResult> LayChiTietThanhToanCTDichVu(int maDV, int maCanHo, int maKy)
        {
            // 1. Lấy tất cả CT_HDDV của CT_DichVu này
            var chiTietHoaDon = await _cT_HDDVRepository.GetByCTDichVuAsync(maDV, maCanHo, maKy);

            if (!chiTietHoaDon.Any())
            {
                return Json(new { success = true, daThanhToan = false, message = "Chưa có thanh toán nào cho kỳ này." });
            }

            var maHDDVList = chiTietHoaDon.Select(ct => ct.MaHDDV).Distinct().ToList();

            // 2. Lấy tất cả hóa đơn
            var hoaDons = await _hdDichVuRepository.GetByMaHDDVListAsync(maHDDVList);

            // 3. Lấy lịch sử trạng thái của từng hóa đơn
            var result = new List<object>();
            foreach (var hd in hoaDons)
            {
                var lichSu = await _lsTTHDDVRepository.GetByMaHDDVAsync(hd.MaHDDV);
                var trangThaiMoiNhat = lichSu.OrderByDescending(ls => ls.ThoiGianThayDoi).FirstOrDefault();

                result.Add(new
                {
                    maHDDV = hd.MaHDDV,
                    ngayThanhToan = hd.NgayThanhToan.ToString("dd/MM/yyyy HH:mm"),
                    phuongThuc = hd.PTTT?.TenPT ?? "Chưa xác định",
                    tongTien = chiTietHoaDon.Where(ct => ct.MaHDDV == hd.MaHDDV).Sum(ct => ct.DonGia),
                    trangThai = trangThaiMoiNhat?.TrangThai?.TenTT ?? "Không xác định",
                    trangThaiMau = trangThaiMoiNhat?.TrangThai?.MaTT == 6 ? "success" : "warning", // giả sử 6 = Đã thanh toán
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