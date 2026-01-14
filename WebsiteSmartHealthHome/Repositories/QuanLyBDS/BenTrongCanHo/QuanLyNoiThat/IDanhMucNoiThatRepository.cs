using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;

namespace WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.QuanLyNoiThat
{
    public interface IDanhMucNoiThatRepository
    {
        Task<IEnumerable<DanhMucNoiThat>> GetAllAsync();
        Task<IEnumerable<DanhMucNoiThat>> GetDisplayedAsync();
        Task<DanhMucNoiThat> GetByIdAsync(int maDMNT);
        Task AddAsync(DanhMucNoiThat danhmucNoiThat);
        Task UpdateAsync(DanhMucNoiThat danhmucNoiThat);
        Task DeleteAsync(int maDMNT);
    }
}
