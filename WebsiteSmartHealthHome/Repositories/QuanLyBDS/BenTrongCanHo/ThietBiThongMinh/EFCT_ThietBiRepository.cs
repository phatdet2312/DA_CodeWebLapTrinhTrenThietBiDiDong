using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh
{
    public class EFCT_ThietBiRepository : ICT_ThietBiRepository
    {
        private readonly ApplicationDbContext _context;
        public EFCT_ThietBiRepository(ApplicationDbContext context) => _context = context;

        public async Task<List<CT_ThietBi>> LayThietBiTheoPhongAsync(int maPhong)
        {
            try
            {
                return await _context.CT_ThietBi
                .Include(tb => tb.LoaiThietBi)
                .Where(tb => tb.MaPhong == maPhong)
                .ToListAsync();
            }
            catch (Exception ex) { 
            
            }
            return null;
            
        }

        public async Task<CT_ThietBi?> GetByIdAsync(int maCT)
        {
            return await _context.CT_ThietBi
                .Include(ct => ct.LoaiThietBi)
                .FirstOrDefaultAsync(ct => ct.MaCT == maCT);
        }

        public async Task<CT_ThietBi?> LayThietBiTheoDeviceIdAsync(string device)
        {
            return await _context.CT_ThietBi
                .Include(ct => ct.LoaiThietBi)
                .FirstOrDefaultAsync(ct => ct.DeviceId == device);
        }

        public async Task CapNhatAsync(CT_ThietBi thietBi)
        {
            try {
                _context.CT_ThietBi.Update(thietBi);
                await _context.SaveChangesAsync();
            } catch { }
           
        }

    }
}
