using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebsiteSmartHealthHome.Models.QuanLyNhanVien;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.VaiTro;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WebsiteSmartHealthHome.Models;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLNhanVien;
using WebsiteSmartHealthHome.Areas.Admin.Models.QuanLyNguoiDung.ViewModel;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebsiteSmartHealthHome.Areas.Admin.APIController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
    public class ApiQuanLyNguoiDungController : ControllerBase
    {
        private readonly UserManager<ThongTinNguoiDung> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ThongTinNguoiDung> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly INhanVienRepository _nhanVienRepository;
        private readonly IVaiTroNhanVienRepository _vaiTroNhanVienRepository;
        private readonly INguoiDungRepository _nguoiDungRepository;

        public ApiQuanLyNguoiDungController(
            UserManager<ThongTinNguoiDung> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<ThongTinNguoiDung> signInManager,
            ApplicationDbContext context,
            IKhachHangRepository khachHangRepository,
            INhanVienRepository nhanVienRepository,
            IVaiTroNhanVienRepository vaiTroNhanVienRepository,
            INguoiDungRepository nguoiDungRepository)
        {
            _userManager = userManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _context = context;
            _khachHangRepository = khachHangRepository;
            _nhanVienRepository = nhanVienRepository;
            _vaiTroNhanVienRepository = vaiTroNhanVienRepository;
            _nguoiDungRepository = nguoiDungRepository;
        }

        // Helper: Kiểm tra người dùng hiện tại có phải Admin không
        private async Task<bool> LaAdminAsync()
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                      ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return false;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var roles = await _userManager.GetRolesAsync(user);
            return roles.Contains("Admin");
        }

        // GET: api/ApiQuanLyNguoiDung/danh-sach
        [HttpGet("danh-sach")]
        public async Task<IActionResult> LayDanhSach(
            string tuKhoaTimKiem = "",
            string chonTrangThai = "active",
            string chonHoatDong = "tatCa")
        {
            if (!await LaAdminAsync())
                return Forbid();

            var users = await _userManager.Users.ToListAsync();
            var result = new List<object>();

            // Lọc trạng thái tài khoản
            users = chonTrangThai switch
            {
                "locked" => users.Where(u => u.LockoutEnd.HasValue && u.LockoutEnd > DateTime.UtcNow).ToList(),
                "active" => users.Where(u => !u.LockoutEnd.HasValue || u.LockoutEnd <= DateTime.UtcNow).ToList(),
                _ => users
            };

            // Lọc hoạt động online/offline
            users = chonHoatDong switch
            {
                "online" => users.Where(u => u.TrangThaiHoatDong).ToList(),
                "offline" => users.Where(u => !u.TrangThaiHoatDong).ToList(),
                _ => users
            };

            // Tìm kiếm (giống web 100%)
            if (!string.IsNullOrEmpty(tuKhoaTimKiem))
            {
                var tuKhoaArray = tuKhoaTimKiem.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var ketQuaTimKiem = new List<ThongTinNguoiDung>();
                var diemSo = new List<int>();

                if (tuKhoaTimKiem.Contains(","))
                {
                    var idArray = tuKhoaTimKiem.Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var danhSachIdHopLe = idArray.Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();
                    ketQuaTimKiem = users.Where(u => danhSachIdHopLe.Contains(u.Id)).ToList();
                }
                else
                {
                    foreach (var user in users)
                    {
                        int diem = TinhSoTuKhop(user, tuKhoaArray);
                        if (diem > 0)
                        {
                            ketQuaTimKiem.Add(user);
                            diemSo.Add(diem);
                        }
                    }
                    // Sắp xếp theo độ liên quan
                    var sorted = ketQuaTimKiem.Zip(diemSo, (u, d) => new { User = u, Diem = d })
                                              .OrderByDescending(x => x.Diem)
                                              .Select(x => x.User)
                                              .ToList();
                    users = sorted.Any() ? sorted : users.Take(3).ToList(); // Nếu không tìm thấy → gợi ý 3 người
                }
                users = ketQuaTimKiem.Any() ? ketQuaTimKiem : users;
            }

            // Build result giống web
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new
                {
                    userId = user.Id,
                    email = user.Email,
                    hoTen = user.HoTen,
                    roles = roles.ToList(),
                    isLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow,
                    isSuperAdmin = user.IsSuperAdmin,
                    trangThaiHoatDong = user.TrangThaiHoatDong,
                    thoiGianBatDauOnline = user.ThoiGianBatDauOnline?.ToString("dd/MM/yyyy HH:mm:ss"),
                    thoiGianOffline = user.ThoiGianOffline?.ToString("dd/MM/yyyy HH:mm:ss")
                });
            }

            return Ok(new { thanhCong = true, danhSach = result });
        }

        private int TinhSoTuKhop(ThongTinNguoiDung user, string[] tuKhoaArray)
        {
            int soTuKhop = 0;
            var email = (" " + (user.Email?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var hoTen = (" " + (user.HoTen?.ToLower() ?? "") + " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tuKhoa in tuKhoaArray)
            {
                if (email.Contains(tuKhoa)) soTuKhop += 2;
                else if (hoTen.Contains(tuKhoa)) soTuKhop += 1;
            }
            return soTuKhop;
        }

        // GET: api/ApiQuanLyNguoiDung/goi-y-tim-kiem
        [HttpGet("goi-y-tim-kiem")]
        public async Task<IActionResult> GoiYTimKiem(string term, string chonTrangThai = "")
        {
            if (!await LaAdminAsync()) return Forbid();

            var users = await _userManager.Users.ToListAsync();

            users = chonTrangThai switch
            {
                "locked" => users.Where(u => u.LockoutEnd.HasValue && u.LockoutEnd > DateTime.UtcNow).ToList(),
                "active" => users.Where(u => !u.LockoutEnd.HasValue || u.LockoutEnd <= DateTime.UtcNow).ToList(),
                _ => users
            };

            string tuKhoa = term.ToLower();
            var goiY = new List<object>();
            var diemSo = new List<int>();

            if (tuKhoa.Contains(","))
            {
                var idArray = tuKhoa.Split(',', StringSplitOptions.RemoveEmptyEntries);
                var danhSachIdHopLe = idArray.Select(id => id.Trim()).Where(id => !string.IsNullOrEmpty(id)).ToList();
                var dem = 0;
                foreach (var user in users)
                {
                    if (dem >= 3) break;
                    if (danhSachIdHopLe.Contains(user.Id))
                    {
                        goiY.Add(new { userId = user.Id, email = user.Email, hoTen = user.HoTen });
                        dem++;
                    }
                }
            }
            else
            {
                foreach (var user in users)
                {
                    int diem = TinhSoKyTuKhop(user, tuKhoa);
                    if (diem > 0)
                    {
                        goiY.Add(new { userId = user.Id, email = user.Email, hoTen = user.HoTen });
                        diemSo.Add(diem);
                    }
                }
                // Sắp xếp
                var sorted = goiY.Zip(diemSo, (g, d) => new { GoiY = g, Diem = d })
                                 .OrderByDescending(x => x.Diem)
                                 .Select(x => x.GoiY)
                                 .Take(3)
                                 .ToList();
                goiY = sorted;
            }

            return Ok(goiY);
        }

        private int TinhSoKyTuKhop(ThongTinNguoiDung user, string tuKhoa)
        {
            int soKyTuKhop = 0;
            var email = user.Email?.ToLower() ?? "";
            var hoTen = user.HoTen?.ToLower() ?? "";
            var tuKhoaArray = tuKhoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var tu in tuKhoaArray)
            {
                if (email.Contains(tu)) soKyTuKhop += tu.Length * 2;
                else if (hoTen.Contains(tu)) soKyTuKhop += tu.Length;
            }
            return soKyTuKhop;
        }

        // GET: api/ApiQuanLyNguoiDung/vai-tro/{userId}
        [HttpGet("vai-tro/{userId}")]
        public async Task<IActionResult> LayVaiTro(string userId)
        {
            if (!await LaAdminAsync()) return Forbid();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng" });

            var currentRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

            return Ok(new
            {
                thanhCong = true,
                currentRoles = currentRoles.ToList(),
                allRoles
            });
        }

        // POST: api/ApiQuanLyNguoiDung/phan-quyen
        [HttpPost("phan-quyen")]
        public async Task<IActionResult> PhanQuyen([FromBody] PhanQuyenModel model)
        {
            if (!await LaAdminAsync()) return Forbid();

            if (string.IsNullOrEmpty(model.UserId))
                return BadRequest(new { thanhCong = false, thongDiep = "Không xác định được người dùng" });

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng" });

            // Bảo vệ Super Admin
            if (user.IsSuperAdmin && (model.SelectedRoles == null || !model.SelectedRoles.Contains("Admin")))
                return BadRequest(new { thanhCong = false, thongDiep = "Siêu admin không thể bỏ vai trò Admin" });

            // Xóa vai trò cũ
            var currentRoles = await _userManager.GetRolesAsync(user);
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                return BadRequest(new { thanhCong = false, thongDiep = "Không thể xóa vai trò cũ" });

            // Thêm vai trò mới
            if (model.SelectedRoles != null && model.SelectedRoles.Any())
            {
                var addResult = await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                if (!addResult.Succeeded)
                    return BadRequest(new { thanhCong = false, thongDiep = "Không thể thêm vai trò mới" });

                // Xử lý bảng NhanVien và VaiTroNhanVien (giống web 100%)
                bool isCustomer = model.SelectedRoles.Contains("Customer");

                var nhanVien = await _nhanVienRepository.GetByUserIdAsync(user.Id);

                if (!isCustomer)
                {
                    if (nhanVien == null)
                    {
                        nhanVien = new NhanVien
                        {
                            UserId = user.Id,
                            TenNV = user.HoTen,
                            NgaySinhNV = user.NgaySinh,
                            DiaChiNV = user.DiaChi,
                            DTNV = user.PhoneNumber,
                            EmailNV = user.Email,
                            AvatarUrl = null
                        };
                        await _nhanVienRepository.AddAsync(nhanVien);
                    }

                    await _vaiTroNhanVienRepository.DeleteByMaNVAsync(nhanVien.MaNV);

                    foreach (var role in model.SelectedRoles)
                    {
                        var vaiTro = new VaiTroNhanVien
                        {
                            MaNV = nhanVien.MaNV,
                            ChucVu = role
                        };
                        await _vaiTroNhanVienRepository.AddAsync(vaiTro);
                    }
                }
                else
                {
                    if (nhanVien != null)
                    {
                        await _vaiTroNhanVienRepository.DeleteByMaNVAsync(nhanVien.MaNV);
                        await _nhanVienRepository.DeleteAsync(nhanVien.MaNV);
                    }
                }
            }
            else
            {
                // Không chọn vai trò nào → mặc định Customer
                var nhanVien = await _nhanVienRepository.GetByUserIdAsync(user.Id);
                if (nhanVien != null)
                {
                    await _vaiTroNhanVienRepository.DeleteByMaNVAsync(nhanVien.MaNV);
                    await _nhanVienRepository.DeleteAsync(nhanVien.MaNV);
                }
            }

            return Ok(new { thanhCong = true, thongDiep = $"Đã cập nhật vai trò cho {user.Email}" });
        }

        // POST: api/ApiQuanLyNguoiDung/thay-doi-trang-thai
        [HttpPost("thay-doi-trang-thai")]
        public async Task<IActionResult> ThayDoiTrangThai([FromBody] ThayDoiTrangThaiModel model)
        {
            if (!await LaAdminAsync()) return Forbid();

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
                return NotFound(new { thanhCong = false, thongDiep = "Không tìm thấy người dùng" });

            if (user.IsSuperAdmin && !model.Status)
                return BadRequest(new { thanhCong = false, thongDiep = "Không thể khóa siêu admin" });

            user.LockoutEnd = model.Status ? (DateTime?)null : DateTime.UtcNow.AddYears(100);
            await _userManager.UpdateAsync(user);

            return Ok(new { thanhCong = true });
        }

        // POST: api/ApiQuanLyNguoiDung/xoa-hang-loat
        [HttpPost("xoa-hang-loat")]
        public async Task<IActionResult> XoaHangLoat([FromBody] XoaHangLoatModel model)
        {
            if (!await LaAdminAsync()) return Forbid();

            if (model.SelectedUserIds == null || !model.SelectedUserIds.Any())
                return BadRequest(new { thanhCong = false, thongDiep = "Chưa chọn người dùng" });

            var usersToDelete = new List<string>();
            var usersToLock = new List<string>();

            foreach (var userId in model.SelectedUserIds)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || user.IsSuperAdmin) continue;

                // Ở đây bạn có thể thêm logic kiểm tra có hóa đơn không (tạm bỏ qua vì chưa có repo)
                // Giả sử tất cả đều được xóa/khóa
                if (model.IsDelete)
                {
                    usersToDelete.Add(userId);
                    usersToLock.Add(userId);
                }
                else
                {
                    usersToLock.Add(userId);
                }
            }

            if (model.IsDelete)
            {
                foreach (var userId in usersToDelete)
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null) await _userManager.DeleteAsync(user);
                }
            }

            foreach (var userId in usersToLock)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    user.LockoutEnd = DateTime.UtcNow.AddYears(100);
                    await _userManager.UpdateAsync(user);
                }
            }

            return Ok(new { thanhCong = true });
        }

        // GET: api/ApiQuanLyNguoiDung/chi-tiet-hoat-dong/{userId}
        [HttpGet("chi-tiet-hoat-dong/{userId}")]
        public async Task<IActionResult> ChiTietHoatDong(string userId)
        {
            if (!await LaAdminAsync()) return Forbid();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { thanhCong = false });

            var data = new
            {
                thoiGianBatDauOnline = user.ThoiGianBatDauOnline?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Chưa có",
                thoiGianOffline = user.TrangThaiHoatDong
                    ? "Đang online"
                    : (user.ThoiGianOffline?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Chưa có")
            };

            return Ok(new { thanhCong = true, data });
        }

        // GET: api/ApiQuanLyNguoiDung/cap-nhat-trang-thai
        [HttpGet("cap-nhat-trang-thai")]
        public async Task<IActionResult> CapNhatTrangThai(DateTime? lastCheck = null)
        {
            if (!await LaAdminAsync()) return Forbid();

            var users = await _nguoiDungRepository.LayDanhSachTheoTrangThaiHoatDongAsync();

            if (!lastCheck.HasValue)
            {
                var result = users.Select(u => new
                {
                    userId = u.Id,
                    trangThaiHoatDong = u.TrangThaiHoatDong,
                    thoiGianOffline = u.ThoiGianOffline?.ToString("HH:mm:ss")
                });

                return Ok(new
                {
                    thanhCong = true,
                    data = result,
                    serverTime = DateTime.Now
                });
            }

            var changedUsers = users
                .Where(u => u.ThoiGianOffline > lastCheck.Value)
                .Select(u => new
                {
                    userId = u.Id,
                    trangThaiHoatDong = u.TrangThaiHoatDong,
                    thoiGianOffline = u.ThoiGianOffline?.ToString("HH:mm:ss")
                })
                .ToList();

            return Ok(new
            {
                thanhCong = true,
                data = changedUsers,
                serverTime = DateTime.Now,
                hasChange = changedUsers.Any()
            });
        }
    }

    // Models nhận từ Flutter
    public class PhanQuyenModel
    {
        public string UserId { get; set; } = string.Empty;
        public List<string>? SelectedRoles { get; set; }
    }

    public class ThayDoiTrangThaiModel
    {
        public string UserId { get; set; } = string.Empty;
        public bool Status { get; set; } // true = hoạt động, false = khóa
    }

    public class XoaHangLoatModel
    {
        public List<string> SelectedUserIds { get; set; } = new();
        public bool IsDelete { get; set; } = false;
    }


}
