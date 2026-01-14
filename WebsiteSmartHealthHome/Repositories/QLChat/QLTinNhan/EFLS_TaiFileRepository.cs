using WebsiteSmartHealthHome.Models.QuanLyChat;

namespace WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan
{
    public class EFLS_TaiFileRepository : ILS_TaiFileRepository
    {
        private readonly ApplicationDbContext _context;

        public EFLS_TaiFileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LS_TaiFile> ThemLichSuTaiFileAsync(int maFile, int maLapChat, int maKH)
        {
            var lichSu = new LS_TaiFile
            {
                MaFile = maFile,
                MaLapChat = maLapChat,
                MaKH = maKH,
                NgayTai = DateTime.Now,
                TrangThai = true
            };

            _context.LS_TaiFile.Add(lichSu);
            await _context.SaveChangesAsync();
            return lichSu;
        }
    }
}
