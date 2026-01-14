using Microsoft.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;
using WebsiteSmartHealthHome.Repositories.QLGmailThongBao;

namespace WebsiteSmartHealthHome.Repositories.QLSucKhoe
{

    public class EFTBGmailSucKhoeRepository : ITBGmailSucKhoeRepository
    {
        private readonly ApplicationDbContext _context;

        public EFTBGmailSucKhoeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ThemThongBaoAsync(TBGmailSucKhoe thongBao)
        {
            if (thongBao == null)
            {
                throw new ArgumentNullException(nameof(thongBao));
            }

            _context.TBGmailSucKhoe.Add(thongBao);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TBGmailSucKhoe>> LayTatCaThongBaoSucKhoeTuMaSucKhoeAsync(int maSucKhoe)
        {
            return await _context.TBGmailSucKhoe
                .Where(t => t.MaSucKhoe == maSucKhoe)
                .ToListAsync();
        }

        public async Task<TBGmailSucKhoe> LayThongBaoTheoMaAsync(int maTB)
        {
            var thongBao = await _context.TBGmailSucKhoe
                //.Include(tb => tb.LichSuTTHD)
                .FirstOrDefaultAsync(tb => tb.MaTB == maTB);

            if (thongBao == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thông báo với MaTB {maTB}.");
            }

            return thongBao;
        }

        public async Task CapNhatThongBaoAsync(TBGmailSucKhoe thongBao)
        {
            if (thongBao == null)
            {
                throw new ArgumentNullException(nameof(thongBao));
            }

            _context.TBGmailSucKhoe.Update(thongBao);
            await _context.SaveChangesAsync();
        }

        public async Task XoaThongBaoAsync(int maTB)
        {
            var thongBao = await _context.TBGmailSucKhoe.FindAsync(maTB);
            if (thongBao != null)
            {
                _context.TBGmailSucKhoe.Remove(thongBao);
                await _context.SaveChangesAsync();
            }
        }
    }
}
