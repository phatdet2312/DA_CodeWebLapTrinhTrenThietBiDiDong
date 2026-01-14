using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;
using WebsiteSmartHealthHome.Models.NguoiDung;

namespace WebsiteSmartHealthHome.Services.Middlewares
{
    /// <summary>
    /// Middleware để cập nhật trạng thái hoạt động của người dùng.
    /// - Kiểm tra mỗi request: Nếu user authenticated, cập nhật ThoiGianOffine = now (last activity).
    /// - Cập nhật ThoiGianBatDauOnline chỉ 1 lần duy nhất khi vào web (dùng session để kiểm tra).
    /// </summary>
    public class CapNhatTrangThaiHoatDongMiddleware
    {
        private readonly RequestDelegate _next;

        public CapNhatTrangThaiHoatDongMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context,
                                       UserManager<ThongTinNguoiDung> userManager)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var user = await userManager.GetUserAsync(context.User);
                if (user != null)
                {
                    // Key session để biết đã "đánh dấu" lần đầu trong phiên hiện tại chưa
                    var key = "DaCapNhatBatDauOnline_" + user.Id;
                    var daCapNhat = context.Session.GetString(key);

                    if (string.IsNullOrEmpty(daCapNhat))
                    {
                        // -------------------- LẦN ĐẦU TRONG SESSION --------------------
                        // (đăng nhập mới, mở tab mới, hoặc session cũ đã mất)
                        user.ThoiGianBatDauOnline = DateTime.Now;   // thời gian bắt đầu phiên
                        user.TrangThaiHoatDong = true;        // bật Online
                        user.ThoiGianOffline = DateTime.Now; // last activity = now
                        await userManager.UpdateAsync(user);

                        context.Session.SetString(key, "true");    // đánh dấu đã xử lý
                    }
                    else
                    {
                        // -------------------- CÁC REQUEST SAU --------------------
                        // nếu đang Online (người dùng vừa thoá web vào lại phiên vẫn còn online giới hạn 1p)
                        if (user.TrangThaiHoatDong)//nếu đang online
                        {
                            
                            user.ThoiGianOffline = DateTime.Now;
                            await userManager.UpdateAsync(user);
                        }

                        // Nếu đang OFFLINE → bật ONLINE (người dùng vừa vào web)
                        else
                        {
                            user.TrangThaiHoatDong = true;
                            user.ThoiGianBatDauOnline = DateTime.Now;
                            user.ThoiGianOffline = DateTime.Now;
                            await userManager.UpdateAsync(user);
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}