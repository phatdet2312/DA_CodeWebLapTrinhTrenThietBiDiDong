using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyChat;
namespace WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan
{
    public class EFTinNhanRepository : ITinNhanRepository
    {
        private readonly ApplicationDbContext _context;
        public EFTinNhanRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> ThemTinNhanAsync(TinNhan tinNhan)
        {
            try
            {
                _context.TinNhan.Add(tinNhan);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                // Ghi log để debug (nếu có)
                Console.WriteLine($"Lỗi lưu tin nhắn: {ex.Message}");
                return false;
            }
        }
        public async Task<object?> LayTinNhanTheoLapChatAsync(int maLapChat, int skip, int take, int maKH)
        {

            var query = _context.TinNhan
                .Include(t => t.CT_LapChat)
                    .ThenInclude(ctlc => ctlc.KhachHang)
                .Include(t => t.FileChats.Where(f => f.TrangThai))
                .Where(t => t.MaLapChat == maLapChat);

                 // === LỌC THEO NGƯỜI DÙNG HIỆN TẠI ===
            var ct = await _context.CT_LapChat
                .FirstOrDefaultAsync(x => x.MaLapChat == maLapChat && x.MaKH == maKH);

            if (ct?.NgayXoaTin != null)
            {
                query = query.Where(t => t.NgayGui > ct.NgayXoaTin);
            }


            var tinNhanList = await query
                .OrderByDescending(t => t.NgayGui)
                .Skip(skip)
                .Take(take)
                .Select(t => new
                {
                    t.MaTin,
                    t.MaKH,
                    t.NoiDung,
                    t.NgayGui,
                    maLapChat = t.MaLapChat,
                    tenKH = t.CT_LapChat.Ten ?? t.CT_LapChat.KhachHang.TenKH,
                    avatarUrl = t.CT_LapChat.KhachHang.AvatarUrl ?? "/images/avatars/default.jpg",
                    // PHÂN LOẠI 3 MẢNG
                    danhSachAnh = t.FileChats
                        .Where(f => f.TrangThai &&
                            (f.LoaiFile == "jpg" || f.LoaiFile == "jpeg" || f.LoaiFile == "png" ||
                             f.LoaiFile == "gif" || f.LoaiFile == "webp"))
                        .Select(f => new { f.MaFile, f.TenFile, f.LoaiFile, f.KichThuoc, f.DuongDan }),
                    danhSachVideo = t.FileChats
                        .Where(f => f.TrangThai &&
                            (f.LoaiFile == "mp4" || f.LoaiFile == "webm" || f.LoaiFile == "ogg"))
                        .Select(f => new { f.MaFile, f.TenFile, f.LoaiFile, f.KichThuoc, f.DuongDan }),
                    danhSachFile = t.FileChats
                        .Where(f => f.TrangThai &&
                            !(f.LoaiFile == "jpg" || f.LoaiFile == "jpeg" || f.LoaiFile == "png" ||
                              f.LoaiFile == "gif" || f.LoaiFile == "webp" ||
                              f.LoaiFile == "mp4" || f.LoaiFile == "webm" || f.LoaiFile == "ogg"))
                        .Select(f => new { f.MaFile, f.TenFile, f.LoaiFile, f.KichThuoc, f.DuongDan })
                })
                .ToArrayAsync();
            return tinNhanList;
        }
        public async Task<TinNhan?> LayTinNhanMoiNhatAsync(int maLapChat)
        {
            return await _context.TinNhan
                    .Include(t => t.CT_LapChat)
                        .ThenInclude(ctlc => ctlc.KhachHang)
                    .Where(t => t.MaLapChat == maLapChat)
                    .OrderByDescending(t => t.NgayGui)
                    .FirstOrDefaultAsync();
        }
        public async Task<int> DemTinNhanAsync(int maLapChat)
        {
            return await _context.TinNhan.CountAsync(t => t.MaLapChat == maLapChat);
        }
        public async Task<int> DemTinNhanTheoNguoiTrongLapChatAsync(int? maLapChat, int maKH)
        {
            var query = _context.TinNhan.AsQueryable();
            if (maLapChat.HasValue) query = query.Where(t => t.MaLapChat == maLapChat.Value);
            return await query.CountAsync(t => t.MaKH == maKH);
        }

        public async Task<int> DemTinNhanChuaDocAsync(int maLapChat, DateTime tuNgay)
        {
            return await _context.TinNhan
                .CountAsync(t => t.MaLapChat == maLapChat && t.NgayGui > tuNgay);
        }

    }
}