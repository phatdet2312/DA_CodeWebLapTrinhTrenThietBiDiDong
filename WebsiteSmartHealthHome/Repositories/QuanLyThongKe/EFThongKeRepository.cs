using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyThongKe;

namespace WebsiteSmartHealthHome.Repositories.QuanLyThongKe
{
    public class EFThongKeRepository : IThongKeRepository
    {
        private readonly ApplicationDbContext _context;

        public EFThongKeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ThongKeViewModel>> GetThongKeAsync(DateTime? startDate, DateTime? endDate)
        {
            // Query HopDong
            var queryHopDong = from hd in _context.HopDong
                               select new
                               {
                                   NgayLap = hd.NgayLap,
                                   GiaThoaThuan = hd.GiaThoaThuan ?? 0,
                                   MaHopDong = hd.MaHopDong
                               };

            if (startDate.HasValue && endDate.HasValue)
            {
                queryHopDong = queryHopDong.Where(x => x.NgayLap >= startDate.Value && x.NgayLap <= endDate.Value);
            }

            var groupedHopDong = await queryHopDong
                .GroupBy(x => x.NgayLap.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    SoHopDongMoi = g.Count(),
                    DoanhThuHopDong = g.Sum(x => x.GiaThoaThuan)
                })
                .ToListAsync();

            // Query HD_HopDong + HD_DichVu (tổng hóa đơn thanh toán)
            var queryHoaDonHopDong = from hdh in _context.HD_HopDong
                                     select new
                                     {
                                         NgayThanhToan = hdh.NgayThanhToan,
                                         MaHDHD = hdh.MaHDHD
                                     };

            var queryHoaDonDichVu = from hdv in _context.HD_DichVu
                                    select new
                                    {
                                        NgayThanhToan = hdv.NgayThanhToan,
                                        MaHDDV = hdv.MaHDDV
                                    };

            if (startDate.HasValue && endDate.HasValue)
            {
                queryHoaDonHopDong = queryHoaDonHopDong.Where(x => x.NgayThanhToan >= startDate.Value && x.NgayThanhToan <= endDate.Value);
                queryHoaDonDichVu = queryHoaDonDichVu.Where(x => x.NgayThanhToan >= startDate.Value && x.NgayThanhToan <= endDate.Value);
            }

            var groupedHoaDonHopDong = await queryHoaDonHopDong
                .GroupBy(x => x.NgayThanhToan.Date)
                .Select(g => new { Ngay = g.Key, SoHoaDon = g.Count() })
                .ToListAsync();

            var groupedHoaDonDichVu = await queryHoaDonDichVu
                .GroupBy(x => x.NgayThanhToan.Date)
                .Select(g => new { Ngay = g.Key, SoHoaDon = g.Count() })
                .ToListAsync();

            // Query phí dịch vụ từ CT_HDDV qua HD_DichVu
            var queryPhiDichVu = from hdv in _context.HD_DichVu
                                 join cth in _context.CT_HDDV on hdv.MaHDDV equals cth.MaHDDV
                                 select new
                                 {
                                     NgayThanhToan = hdv.NgayThanhToan,
                                     DonGia = cth.DonGia,
                                     SL = cth.SL
                                 };

            if (startDate.HasValue && endDate.HasValue)
            {
                queryPhiDichVu = queryPhiDichVu.Where(x => x.NgayThanhToan >= startDate.Value && x.NgayThanhToan <= endDate.Value);
            }

            var groupedPhiDichVu = await queryPhiDichVu
                .GroupBy(x => x.NgayThanhToan.Date)
                .Select(g => new
                {
                    Ngay = g.Key,
                    PhiDichVu = g.Sum(x => x.DonGia * x.SL)
                })
                .ToListAsync();

            // Kết hợp tất cả theo ngày
            var allDates = groupedHopDong.Select(g => g.Ngay)
                .Union(groupedHoaDonHopDong.Select(g => g.Ngay))
                .Union(groupedHoaDonDichVu.Select(g => g.Ngay))
                .Union(groupedPhiDichVu.Select(g => g.Ngay))
                .OrderBy(d => d)
                .ToList();

            var result = allDates.Select(date => new ThongKeViewModel
            {
                NgayThongKe = date.ToString("dd-MM-yyyy"),
                SoHopDongMoi = groupedHopDong.FirstOrDefault(g => g.Ngay == date)?.SoHopDongMoi ?? 0,
                SoHoaDonThanhToan = (groupedHoaDonHopDong.FirstOrDefault(g => g.Ngay == date)?.SoHoaDon ?? 0) +
                                     (groupedHoaDonDichVu.FirstOrDefault(g => g.Ngay == date)?.SoHoaDon ?? 0),
                DoanhThuHopDong = (double)(groupedHopDong.FirstOrDefault(g => g.Ngay == date)?.DoanhThuHopDong ?? 0) / 1000000,
                PhiDichVu = (double)(groupedPhiDichVu.FirstOrDefault(g => g.Ngay == date)?.PhiDichVu ?? 0) / 1000000,
                TongDoanhThu = ((double)(groupedHopDong.FirstOrDefault(g => g.Ngay == date)?.DoanhThuHopDong ?? 0) +
                                (double)(groupedPhiDichVu.FirstOrDefault(g => g.Ngay == date)?.PhiDichVu ?? 0)) / 1000000
            }).ToList();

            return result;
        }
    }
}
