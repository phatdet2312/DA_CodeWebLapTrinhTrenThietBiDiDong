using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Text.RegularExpressions;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;

namespace WebsiteSmartHealthHome.Services.Hubs
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

    public class ThongBaoSucKhoeHub : Hub
    {
        private readonly IKhachHangRepository _khachHangRepository;
        private readonly UserManager<ThongTinNguoiDung> _userManager;

        public ThongBaoSucKhoeHub(IKhachHangRepository khachHangRepository, UserManager<ThongTinNguoiDung> userManager)
        {
            _khachHangRepository = khachHangRepository;
            _userManager = userManager;
        }

        public override async Task OnConnectedAsync()
        {
            var user = Context.User;
            Console.WriteLine($"SignalR: Client đang kết nối... User authenticated: {user?.Identity?.IsAuthenticated ?? false}");

            if (user == null || !user.Identity.IsAuthenticated)
            {
                Console.WriteLine("SignalR: User không authenticated → từ chối kết nối");
                Context.Abort();
                return;
            }

            var identityUser = await _userManager.GetUserAsync(user);
            if (identityUser == null)
            {
                Console.WriteLine("SignalR: Không tìm thấy identityUser");
                return;
            }

            Console.WriteLine($"SignalR: UserId = {identityUser.Id}, Email = {identityUser.Email}");

            var kh = await _khachHangRepository.GetByUserIdAsync(identityUser.Id);
            if (kh != null)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{kh.MaKH}");
                Console.WriteLine($"SignalR: Đã thêm vào group User_{kh.MaKH}");
            }
            else
            {
                Console.WriteLine("SignalR: Không tìm thấy KhachHang cho user này");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Optional: remove from group
            await base.OnDisconnectedAsync(exception);
        }
    }
}
