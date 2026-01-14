using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using WebsiteSmartHealthHome.Models.NguoiDung;

namespace WebsiteSmartHealthHome.Services.Middlewares
{
    /// <summary>
    /// Background service kiểm tra trạng thái offline định kỳ (mỗi 3 phút).
    /// - Lấy tất cả user có TrangThaiHoatDong = true.
    /// - Nếu ThoiGianOffine < now - 1 phút (không hoạt động), set TrangThaiHoatDong = false, ThoiGianOffine = now.
    /// </summary>
    public class KiemTraTrangThaiOfflineService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _interval = TimeSpan.FromSeconds(60);

        public KiemTraTrangThaiOfflineService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await KiemTraVaCapNhatOffline(stoppingToken);
                await Task.Delay(_interval, stoppingToken);
            }
        }

        private async Task KiemTraVaCapNhatOffline(CancellationToken cancellationToken)
        {
            // Tạo scope mới để lấy UserManager
            using var scope = _scopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ThongTinNguoiDung>>();
            
            // Lấy tất cả user đang online
            var usersOnline = await userManager.Users
                .Where(u => u.TrangThaiHoatDong)
                .ToListAsync(cancellationToken);

            var now = DateTime.Now;
            foreach (var user in usersOnline)
            {
                //  Nếu không hoạt động >= 60 giây → set offline (set 51s để trừ đi độ trể)
                if (user.ThoiGianOffline.HasValue &&
                    user.ThoiGianOffline.Value <= now.AddSeconds(-51))
                {
                    user.TrangThaiHoatDong = false;
                    user.ThoiGianOffline = now; // Thời gian offline cuối cùng
                    await userManager.UpdateAsync(user);
                }
            }
        }
    }
}