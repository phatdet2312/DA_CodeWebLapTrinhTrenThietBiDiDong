using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;

namespace WebsiteSmartHealthHome.Repositories.QuanLyDichVu
{
    public class EFCT_DichVuRepository : ICT_DichVuRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ITrangThaiRepository _trangThaiRepository;

        public EFCT_DichVuRepository(
            ITrangThaiRepository trangThaiRepository,
            ApplicationDbContext context)
        {
           _trangThaiRepository = trangThaiRepository;
            _context = context;
        }

        public async Task<IEnumerable<CT_DichVu>> GetAllByMaDVAsync(int maDV)
        {
            return await _context.CT_DichVu
                .Include(ct => ct.CanHo)
                    .ThenInclude(ch => ch.Tang)
                        .ThenInclude(t => t.ToaNha)
                .Include(ct => ct.DichVu)
                .Include(ct => ct.ky)
                .Where(ct => ct.MaDV == maDV)
                .ToListAsync();
        }

        public async Task<CT_DichVu> GetByIdAsync(int maDV, int maCanHo, int maKy)
        {
            return await _context.CT_DichVu
                .Include(ct => ct.CanHo).ThenInclude(c => c.Tang).ThenInclude(t => t.ToaNha)
                .Include(ct => ct.DichVu)
                .Include(ct => ct.ky)
                .FirstOrDefaultAsync(ct =>
                    ct.MaDV == maDV &&
                    ct.MaCanHo == maCanHo &&
                    ct.MaKy == maKy);
        }

        public async Task CapNhatCT_DichVuAsync(CT_DichVu ct)
        {
            _context.CT_DichVu.Update(ct);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<CT_DichVu>> GetCTDichVuByMaDVAsync(int maDV)
        {
            return await _context.CT_DichVu
                .Include(ct => ct.CanHo!)
                    .ThenInclude(ch => ch.Tang!)
                        .ThenInclude(t => t.ToaNha)
                .Include(ct => ct.DichVu)
                .Include(ct => ct.ky)
                .Where(ct => ct.MaDV == maDV)
                .ToListAsync();
        }
        public async Task<List<CT_DichVu>> KiemTraTonTaiHangLoatAsync(int maDV, List<int> danhSachMaCanHo, List<int> danhSachMaKy)
        {
            return await _context.CT_DichVu
                .Where(x => x.MaDV == maDV &&
                            danhSachMaCanHo.Contains(x.MaCanHo) &&
                            danhSachMaKy.Contains(x.MaKy))
                .Select(x => new CT_DichVu { MaCanHo = x.MaCanHo, MaKy = x.MaKy })
                .ToListAsync();
        }

        public async Task GanKyChoNhieuCanHoAsync(List<CT_DichVu> danhSachCT)
        {
            if (!danhSachCT.Any()) return;

            var maDV = danhSachCT.First().MaDV;
            var maCanHoList = danhSachCT.Select(x => x.MaCanHo).Distinct().ToList();
            var maKyList = danhSachCT.Select(x => x.MaKy).Distinct().ToList();

            // GỌI QUA REPOSITORY – ĐÚNG NGUYÊN TẮC!
            var tonTaiList = await KiemTraTonTaiHangLoatAsync(maDV, maCanHoList, maKyList);

            foreach (var ct in danhSachCT)
            {
                bool tonTai = tonTaiList.Any(t => t.MaCanHo == ct.MaCanHo && t.MaKy == ct.MaKy);
                if (!tonTai)
                {
                    _context.CT_DichVu.Add(ct);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> CoTrongHoaDonDichVuAsync(int maDV, int maCanHo, int maKy)
        {
            return await _context.CT_HDDV
                .AnyAsync(ct => ct.MaDV == maDV && ct.MaCanHo == maCanHo && ct.MaKy == maKy);
        }

        public async Task XoaCT_DichVuAsync(CT_DichVu ct)
        {
            _context.CT_DichVu.Remove(ct);
            await _context.SaveChangesAsync();
        }


        public async Task<Dictionary<int, int>> GetSoHoaDonChuaThanhToanAsync(int maKH)
        {
            // 1. Lấy tất cả căn hộ của khách hàng
            var maCanHoList = await _context.HopDong
                .Where(hd => hd.MaKH == maKH && hd.TrạngThaiHD == true)
                .Select(hd => hd.MaCanHo)
                .ToListAsync();

            if (!maCanHoList.Any()) return new Dictionary<int, int>();

            // 2. Lấy tất cả CT_DichVu của các căn hộ này
            var ctDichVuList = await _context.CT_DichVu
                .Where(ct => maCanHoList.Contains(ct.MaCanHo) && ct.Gia.HasValue && ct.Gia > 0)
                .Select(ct => new { ct.MaDV, ct.MaCanHo, ct.MaKy })
                .ToListAsync();

            // 3. Lấy tất cả hóa đơn có trạng thái "Đã thanh toán" (chỉ cần MaHDDV)
            var maTTDaThanhToan = await _trangThaiRepository.GetByTenAsync("Đã thanh toán");
            var hoaDonDaThanhToan = await _context.LS_TTHDDV
                .Where(ls => ls.MaTT == maTTDaThanhToan.MaTT)
                .Select(ls => ls.MaHDDV)
                .ToHashSetAsync();

            // 4. Lấy tất cả CT_HDDV thuộc các hóa đơn ĐÃ THANH TOÁN
            var ctHddvDaThanhToan = await _context.CT_HDDV
                .Where(ct => hoaDonDaThanhToan.Contains(ct.MaHDDV))
                .Select(ct => new { ct.MaDV, ct.MaCanHo, ct.MaKy })
                .ToListAsync();

            // 5. Tính số lượng chưa thanh toán theo MaDV
            var result = new Dictionary<int, int>();

            foreach (var ct in ctDichVuList)
            {
                bool daThanhToan = ctHddvDaThanhToan
                    .Any(h => h.MaDV == ct.MaDV && h.MaCanHo == ct.MaCanHo && h.MaKy == ct.MaKy);

                if (!daThanhToan)
                {
                    if (!result.ContainsKey(ct.MaDV))
                        result[ct.MaDV] = 0;
                    result[ct.MaDV]++;
                }
            }

            return result;
        }



        public async Task<List<CT_DichVu>> GetKyChuaThanhToanByDichVuAsync(int maKH, int maDV)
        {
            // 1. Lấy danh sách căn hộ đang có hợp đồng của khách
            var maCanHoList = await _context.HopDong
                .Where(hd => hd.MaKH == maKH && hd.TrạngThaiHD == true)
                .Select(hd => hd.MaCanHo)
                .ToListAsync();

            if (!maCanHoList.Any()) return new List<CT_DichVu>();

            // 2. Lấy tất cả CT_DichVu của dịch vụ này thuộc các căn hộ trên
            var tatCaKy = await _context.CT_DichVu
                .Include(ct => ct.CanHo)
                    .ThenInclude(c => c!.Tang)
                    .ThenInclude(t => t!.ToaNha)
                .Include(ct => ct.DichVu)
                .Include(ct => ct.ky)
                .Where(ct => ct.MaDV == maDV && maCanHoList.Contains(ct.MaCanHo) && ct.Gia.HasValue && ct.Gia > 0)
                .ToListAsync();

            if (!tatCaKy.Any()) return new List<CT_DichVu>();

            // 3. Lấy MaTT "Đã thanh toán" từ Repository (chuẩn!)
            var trangThaiDaThanhToan = await _trangThaiRepository.GetByTenAsync("Đã thanh toán");

            // 4. Lấy danh sách MaHDDV có trạng thái mới nhất là "Đã thanh toán"
            var hoaDonDaThanhToan = await _context.LS_TTHDDV
                .Where(ls => ls.MaTT == trangThaiDaThanhToan.MaTT)
                .Select(ls => ls.MaHDDV)
                .ToHashSetAsync();

            // 5. Lấy tất cả CT_HDDV thuộc các hóa đơn ĐÃ THANH TOÁN
            var kyDaThanhToan = await _context.CT_HDDV
                .Where(ct => ct.MaDV == maDV && hoaDonDaThanhToan.Contains(ct.MaHDDV))
                .Select(ct => new { ct.MaCanHo, ct.MaKy })
                .ToHashSetAsync();

            // 6. Lọc ra những kỳ CHƯA được thanh toán (thực sự)
            var kyChuaThanhToan = tatCaKy
                .Where(ct => !kyDaThanhToan.Any(k => k.MaCanHo == ct.MaCanHo && k.MaKy == ct.MaKy))
                .ToList();

            return kyChuaThanhToan;
        }




    }
}
