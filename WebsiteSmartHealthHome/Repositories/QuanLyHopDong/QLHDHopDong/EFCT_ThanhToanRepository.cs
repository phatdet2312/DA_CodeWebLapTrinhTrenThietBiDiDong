using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;

namespace WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong
{
    public class EFCT_ThanhToanRepository : ICT_ThanhToanRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ITrangThaiRepository _trangThaiRepository;

        public EFCT_ThanhToanRepository(ITrangThaiRepository trangThaiRepository, ApplicationDbContext context)
        {
            _trangThaiRepository = trangThaiRepository;
            _context = context;
        }

        public async Task<IEnumerable<CT_ThanhToan>> GetAllByMaLoaiTTAsync(int maLoaiTT)
        {
            return await _context.CT_ThanhToan
                .Include(ct => ct.CanHo)
                    .ThenInclude(ch => ch.Tang)
                        .ThenInclude(t => t.ToaNha)
                .Include(ct => ct.LoaiTTHD)
                .Include(ct => ct.kyTT)
                .Where(ct => ct.MaLoaiTT == maLoaiTT)
                .ToListAsync();
        }

        public async Task<CT_ThanhToan> GetByIdAsync(int maLoaiTT, int maCanHo, int maKyTT)
        {
            return await _context.CT_ThanhToan
                .Include(ct => ct.CanHo).ThenInclude(c => c.Tang).ThenInclude(t => t.ToaNha)
                .Include(ct => ct.LoaiTTHD)
                .Include(ct => ct.kyTT)
                .FirstOrDefaultAsync(ct =>
                    ct.MaLoaiTT == maLoaiTT &&
                    ct.MaCanHo == maCanHo &&
                    ct.MaKyTT == maKyTT);
        }

        public async Task CapNhatCT_ThanhToanAsync(CT_ThanhToan ct)
        {
            _context.CT_ThanhToan.Update(ct);
            await _context.SaveChangesAsync();
        }

        public async Task AddAsync(CT_ThanhToan ct)
        {
            _context.CT_ThanhToan.Add(ct);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CT_ThanhToan>> GetCTThanhToanByMaLoaiTTAsync(int maLoaiTT)
        {
            return await _context.CT_ThanhToan
                .Include(ct => ct.CanHo!)
                    .ThenInclude(ch => ch.Tang!)
                        .ThenInclude(t => t.ToaNha)
                .Include(ct => ct.LoaiTTHD)
                .Include(ct => ct.kyTT)
                .Where(ct => ct.MaLoaiTT == maLoaiTT)
                .ToListAsync();
        }

        public async Task<List<CT_ThanhToan>> KiemTraTonTaiHangLoatAsync(int maLoaiTT, List<int> danhSachMaCanHo, List<int> danhSachMaKyTT)
        {
            return await _context.CT_ThanhToan
                .Where(x => x.MaLoaiTT == maLoaiTT &&
                            danhSachMaCanHo.Contains(x.MaCanHo) &&
                            danhSachMaKyTT.Contains(x.MaKyTT))
                .Select(x => new CT_ThanhToan { MaCanHo = x.MaCanHo, MaKyTT = x.MaKyTT })
                .ToListAsync();
        }

        public async Task GanKyTTChoNhieuCanHoAsync(List<CT_ThanhToan> danhSachCT)
        {
            if (!danhSachCT.Any()) return;
            var maLoaiTT = danhSachCT.First().MaLoaiTT;
            var maCanHoList = danhSachCT.Select(x => x.MaCanHo).Distinct().ToList();
            var maKyTTList = danhSachCT.Select(x => x.MaKyTT).Distinct().ToList();

            var tonTaiList = await KiemTraTonTaiHangLoatAsync(maLoaiTT, maCanHoList, maKyTTList);
            foreach (var ct in danhSachCT)
            {
                bool tonTai = tonTaiList.Any(t => t.MaCanHo == ct.MaCanHo && t.MaKyTT == ct.MaKyTT);
                if (!tonTai)
                {
                    _context.CT_ThanhToan.Add(ct);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CoTrongHoaDonHopDongAsync(int maLoaiTT, int maCanHo, int maKyTT)
        {
            return await _context.CT_HDHD
                .AnyAsync(ct => ct.MaLoaiTT == maLoaiTT && ct.MaCanHo == maCanHo && ct.MaKyTT == maKyTT);
        }

        public async Task XoaCT_ThanhToanAsync(CT_ThanhToan ct)
        {
            _context.CT_ThanhToan.Remove(ct);
            await _context.SaveChangesAsync();
        }

        public async Task<Dictionary<int, int>> GetSoHoaDonChuaThanhToanAsync(int maKH)
        {
            var maCanHoList = await _context.HopDong
                .Where(hd => hd.MaKH == maKH && hd.TrạngThaiHD == true)
                .Select(hd => hd.MaCanHo)
                .ToListAsync();

            if (!maCanHoList.Any()) return new Dictionary<int, int>();

            var ctThanhToanList = await _context.CT_ThanhToan
                .Where(ct => maCanHoList.Contains(ct.MaCanHo) && ct.Gia.HasValue && ct.Gia > 0)
                .Select(ct => new { ct.MaLoaiTT, ct.MaCanHo, ct.MaKyTT })
                .ToListAsync();

            var maTTDaThanhToan = await _trangThaiRepository.GetByTenAsync("Đã thanh toán");
            var hoaDonDaThanhToan = await _context.LS_TTHDHD
                .Where(ls => ls.MaTT == maTTDaThanhToan.MaTT)
                .Select(ls => ls.MaHDHD)
                .ToHashSetAsync();

            var ctHddvDaThanhToan = await _context.CT_HDHD
                .Where(ct => hoaDonDaThanhToan.Contains(ct.MaHDHD))
                .Select(ct => new { ct.MaLoaiTT, ct.MaCanHo, ct.MaKyTT })
                .ToListAsync();

            var result = new Dictionary<int, int>();
            foreach (var ct in ctThanhToanList)
            {
                bool daThanhToan = ctHddvDaThanhToan
                    .Any(h => h.MaLoaiTT == ct.MaLoaiTT && h.MaCanHo == ct.MaCanHo && h.MaKyTT == ct.MaKyTT);
                if (!daThanhToan)
                {
                    if (!result.ContainsKey(ct.MaLoaiTT))
                        result[ct.MaLoaiTT] = 0;
                    result[ct.MaLoaiTT]++;
                }
            }
            return result;
        }

        public async Task<List<CT_ThanhToan>> GetKyTTChuaThanhToanByLoaiTTAsync(int maKH, int maLoaiTT)
        {
            var maCanHoList = await _context.HopDong
                .Where(hd => hd.MaKH == maKH && hd.TrạngThaiHD == true)
                .Select(hd => hd.MaCanHo)
                .ToListAsync();

            if (!maCanHoList.Any()) return new List<CT_ThanhToan>();

            var tatCaKy = await _context.CT_ThanhToan
                .Include(ct => ct.CanHo)
                    .ThenInclude(c => c!.Tang)
                    .ThenInclude(t => t!.ToaNha)
                .Include(ct => ct.LoaiTTHD)
                .Include(ct => ct.kyTT)
                .Where(ct => ct.MaLoaiTT == maLoaiTT && maCanHoList.Contains(ct.MaCanHo) && ct.Gia.HasValue && ct.Gia > 0)
                .ToListAsync();

            if (!tatCaKy.Any()) return new List<CT_ThanhToan>();

            var trangThaiDaThanhToan = await _trangThaiRepository.GetByTenAsync("Đã thanh toán");

            var hoaDonDaThanhToan = await _context.LS_TTHDHD
                .Where(ls => ls.MaTT == trangThaiDaThanhToan.MaTT)
                .Select(ls => ls.MaHDHD)
                .ToHashSetAsync();

            var kyDaThanhToan = await _context.CT_HDHD
                .Where(ct => ct.MaLoaiTT == maLoaiTT && hoaDonDaThanhToan.Contains(ct.MaHDHD))
                .Select(ct => new { ct.MaCanHo, ct.MaKyTT })
                .ToHashSetAsync();

            var kyChuaThanhToan = tatCaKy
                .Where(ct => !kyDaThanhToan.Any(k => k.MaCanHo == ct.MaCanHo && k.MaKyTT == ct.MaKyTT))
                .ToList();

            return kyChuaThanhToan;
        }
    }
}
