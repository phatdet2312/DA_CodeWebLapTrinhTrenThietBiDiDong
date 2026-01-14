using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong
{
    public class EFHopDongRepository : IHopDongRepository
    {
        private readonly ApplicationDbContext _context;

        public EFHopDongRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy toàn bộ danh sách hợp đồng
        public async Task<IEnumerable<HopDong>> GetAllAsync()
        {
            return await _context.HopDong
                .Include(hd => hd.KhachHang)
                    .ThenInclude(kh => kh.User)
                .Include(hd => hd.CanHo)
                    .ThenInclude(ch => ch.Tang)
                        .ThenInclude(t => t.ToaNha)
                .Include(hd => hd.LoaiHopDong)
                .Include(hd => hd.VaiTroHD)
                .Include(hd => hd.NhanVien)
                .Include(hd => hd.DSA_HopDongS)
                .ToListAsync();
        }




        // Lấy 1 hợp đồng theo id
        public async Task<HopDong?> GetByIdAsync(int? id)
        {
            return await _context.HopDong
                .Include(hd => hd.KhachHang)
                    .ThenInclude(kh => kh.User)
                .Include(hd => hd.CanHo)
                    .ThenInclude(ch => ch.Tang)
                        .ThenInclude(t => t.ToaNha)
                .Include(hd => hd.LoaiHopDong)
                .Include(hd => hd.VaiTroHD)
                .Include(hd => hd.NhanVien)
                .Include(hd => hd.DSA_HopDongS)
                .FirstOrDefaultAsync(hd => hd.MaHopDong == id);
        }

        public async Task<HopDong?> layHopDongTheoMaKHdAsync(int? maKH)
        {
            return await _context.HopDong
                .Include(hd => hd.KhachHang)
                    .ThenInclude(kh => kh.User)
                .Include(hd => hd.CanHo)
                    .ThenInclude(ch => ch.Tang)
                        .ThenInclude(t => t.ToaNha)
                .FirstOrDefaultAsync(hd => hd.MaKH == maKH && hd.TrạngThaiHD == true);
        }

        public async Task<HopDong?> GetHopDongHienTaiCuaKhachHangAsync(int maKH)
        {
            return await _context.HopDong
                .Include(hd => hd.KhachHang)
                .Include(hd => hd.CanHo)
                    .ThenInclude(ch => ch!.Tang)
                    .ThenInclude(t => t!.ToaNha)
                .Include(hd => hd.LoaiHopDong)
                .Include(hd => hd.VaiTroHD)
                .Where(hd => hd.MaKH == maKH
                          && hd.TrạngThaiHD == true ) // Còn hiệu lực
                .OrderByDescending(hd => hd.NgayHieuLuc)
                .FirstOrDefaultAsync();
        }


        public async Task AddAsync(HopDong hopDong)
        {
            _context.HopDong.Add(hopDong);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(HopDong hopDong)
        {
            _context.HopDong.Update(hopDong);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hopDong = await _context.HopDong
                .Include(hd => hd.DSA_HopDongS)
                .FirstOrDefaultAsync(hd => hd.MaHopDong == id);

            if (hopDong == null) return;

            // Xóa ảnh hợp đồng
            if (hopDong.UrlAnhHD != null)
            {
                var imagePath = Path.Combine("wwwroot", hopDong.UrlAnhHD.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // Xóa ảnh bổ sung
            if (hopDong.DSA_HopDongS != null && hopDong.DSA_HopDongS.Any())
            {
                foreach (var anh in hopDong.DSA_HopDongS)
                {
                    var imagePath = Path.Combine("wwwroot", anh.UrlAnh.TrimStart('/'));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }
            }

            _context.HopDong.Remove(hopDong);
            await _context.SaveChangesAsync();
        }


        public async Task<List<int>> LayListMaKHTheoToaNhaAsync(int maToaNha)
        {
            return await _context.HopDong
                .Include(hd => hd.CanHo)
                    .ThenInclude(ch => ch.Tang)
                .Where(hd => hd.CanHo.Tang.MaToaNha == maToaNha && hd.TrạngThaiHD == true) // Hiệu lực
                .Select(hd => hd.MaKH)
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<int>> LayListMaKHTheoTangAsync(int maTang)
        {
            return await _context.HopDong
                .Include(hd => hd.CanHo)
                .Where(hd => hd.CanHo.MaTang == maTang && hd.TrạngThaiHD == true)
                .Select(hd => hd.MaKH)
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<int>> LayListMaKHTheoCanHoAsync(int maCanHo)
        {
            return await _context.HopDong
                .Where(hd => hd.MaCanHo == maCanHo && hd.TrạngThaiHD == true)
                .Select(hd => hd.MaKH)
                .Distinct()
                .ToListAsync();
        }


        public async Task<HopDong> LayHopDongTuaMaKhachHangVaMaCanHoAsync(int maKhachHang, int maCanHo)
        {
            return await _context.HopDong.FirstOrDefaultAsync(k => k.MaKH == maKhachHang && k.MaCanHo == maCanHo);
        }


        public async Task<HopDong?> GetChuSoHuuHienTaiAsync(int maCanHo)
        {
            return await _context.HopDong
                .Include(hd => hd.KhachHang)
                .Include(hd => hd.CanHo)
                    .ThenInclude(ch => ch!.Tang)
                    .ThenInclude(t => t!.ToaNha)
                .Where(hd => hd.MaCanHo == maCanHo
                          && hd.TrạngThaiHD == true  // Hợp đồng còn hiệu lực
                          && (hd.VaiTroHD.TenVaiTro == "Người mua" || hd.VaiTroHD.TenVaiTro == "Người thuê")) // Là chủ sở hữu
                .OrderByDescending(hd => hd.NgayHieuLuc) // Hợp đồng mới nhất (nếu có nhiều)
                .FirstOrDefaultAsync();
        }



    }
}
