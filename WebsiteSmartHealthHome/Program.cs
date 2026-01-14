using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebsiteSmartHealthHome.Controllers;
using WebsiteSmartHealthHome.Models.NguoiDung;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Repositories.QLBanner;
using WebsiteSmartHealthHome.Repositories.QLChat.QLTinNhan;
using WebsiteSmartHealthHome.Repositories.QLChat;
using WebsiteSmartHealthHome.Repositories.QLGmailThongBao;
using WebsiteSmartHealthHome.Repositories.QLKhachHang;
using WebsiteSmartHealthHome.Repositories.QLLich;
using WebsiteSmartHealthHome.Repositories.QLNguoiDung;
using WebsiteSmartHealthHome.Repositories.QLNhanVien;
using WebsiteSmartHealthHome.Repositories.QLSucKhoe;
using WebsiteSmartHealthHome.Repositories.QLTrangThai;
using WebsiteSmartHealthHome.Repositories.QuanLyBanBe;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.QuanLyNoiThat;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanho;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Repositories.QuanLyBDS;
using WebsiteSmartHealthHome.Repositories.QuanLyDichVu;
using WebsiteSmartHealthHome.Repositories.QuanLyHienTrang;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong.QLHDHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyHopDong;
using WebsiteSmartHealthHome.Repositories.QuanLyPTTT;
using WebsiteSmartHealthHome.Repositories.QuanLyThongKe;
using WebsiteSmartHealthHome.Repositories.QuanLyTTTTvaMucTT;
using WebsiteSmartHealthHome.Services.AITuVan;
using WebsiteSmartHealthHome.Services.GuiEmailTHongBao;
using WebsiteSmartHealthHome.Services.Hubs;
using WebsiteSmartHealthHome.Services.MQTT;
using WebsiteSmartHealthHome.Services.VnPay;


// Using cho Swagger
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Razor Pages + MVC + API controllers
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// Identity
builder.Services.AddIdentity<ThongTinNguoiDung, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 0;
})
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Authentication: Cookie + Google + JWT (riêng biệt)
builder.Services.AddAuthentication()
    .AddCookie()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration.GetSection("GoogleKeys:ClientId").Value;
        options.ClientSecret = builder.Configuration.GetSection("GoogleKeys:ClientSecret").Value;
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Home/BaoLoi";
});

// Email sender
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

// Repositories & Services
builder.Services.AddScoped<INguoiDungRepository, EFNguoiDungRepository>();
builder.Services.AddScoped<IPTTTRepository, EFPTTTRepository>();
builder.Services.AddScoped<ITrangThaiRepository, EFTrangThaiRepository>();
builder.Services.AddScoped<IVnPayService, VnPayService>();
builder.Services.AddScoped<IKhachHangRepository, EFKhachHangRepository>();
builder.Services.AddScoped<IThongKeRepository, EFThongKeRepository>();
builder.Services.AddScoped<INhanVienRepository, EFNhanVienRepository>();
builder.Services.AddScoped<IVaiTroNhanVienRepository, EFVaiTroNhanVienRepository>();
builder.Services.AddScoped<IBannerQuangCaoRepository, EFBannerQuangCaoRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IGmailThongBaoRepository, EFGmailThongBaoRepository>();
builder.Services.AddScoped<IDanhMucNoiThatRepository, EFDanhMucNoiThatRepository>();
builder.Services.AddScoped<IHienTrangRepository, EFHienTrangRepository>();
builder.Services.AddScoped<IToaNhaRepository, EFToaNhaRepository>();
builder.Services.AddScoped<ITangRepository, EFTangRepository>();
builder.Services.AddScoped<ITTTTvaMucTTRepository, EFttttvaMucTTRepository>();
builder.Services.AddScoped<IBanBeRepository, EFBanBeRepository>();
builder.Services.AddScoped<IHopDongRepository, EFHopDongRepository>();
builder.Services.AddScoped<ICanHoRepository, EFCanHoRepository>();
builder.Services.AddScoped<IDSACanHoRepository, EFDSACanHoRepository>();
builder.Services.AddScoped<IPhongRepository, EFPhongRepository>();
builder.Services.AddScoped<IDSAPhongRepository, EFDSAPhongRepository>();
builder.Services.AddScoped<ILapChatRepository, EFLapChatRepository>();
builder.Services.AddScoped<ICT_LapChatRepository, EFCT_LapChatRepository>();
builder.Services.AddScoped<ITinNhanRepository, EFTinNhanRepository>();
builder.Services.AddScoped<IFileChatRepository, EFFileChatRepository>();
builder.Services.AddScoped<ILS_TaiFileRepository, EFLS_TaiFileRepository>();
builder.Services.AddScoped<IDichVuRepository, EFDichVuRepository>();
builder.Services.AddScoped<IKyRepository, EFKyRepository>();
builder.Services.AddScoped<ICT_DichVuRepository, EFCT_DichVuRepository>();
builder.Services.AddScoped<IDSA_HopDongRepository, EFDSA_HopDongRepository>();
builder.Services.AddScoped<ILoaiHopDongRepository, EFLoaiHopDongRepository>();
builder.Services.AddScoped<IVaiTroHDRepository, EFVaiTroHDRepository>();
builder.Services.AddScoped<IHD_DichVuRepository, EFHD_DichVuRepository>();
builder.Services.AddScoped<ILS_TTHDDVRepository, EFLS_TTHDDVRepository>();
builder.Services.AddScoped<ICT_HDDVRepository, EFCT_HDDVRepository>();
builder.Services.AddScoped<ICT_ThanhToanRepository, EFCT_ThanhToanRepository>();
builder.Services.AddScoped<ICT_HDHDRepository, EFCT_HDHDRepository>();
builder.Services.AddScoped<ILoaiTTHDRepository, EFLoaiTTHDRepository>();
builder.Services.AddScoped<IHD_HopDongRepository, EFHD_HopDongRepository>();
builder.Services.AddScoped<IKyTTRepository, EFKyTTRepository>();
builder.Services.AddScoped<ILS_TTHDHDRepository, EFLS_TTHDHDRepository>();
builder.Services.AddScoped<ITBGmailHDDVRepository, EFTBGmailHDDVRepository>();
builder.Services.AddScoped<ITB_GmailHDHDRepository, EFTB_GmailHDHDRepository>();
builder.Services.AddScoped<ICT_ThietBiRepository, EFCT_ThietBiRepository>();
builder.Services.AddScoped<ILichRepository, EFLichRepository>();
builder.Services.AddScoped<ISuKienRepository, EFSuKienRepository>();
builder.Services.AddSingleton<IMqttDieuKhienService, MqttDieuKhienService>();
builder.Services.AddScoped<IChiSoSucKhoeRepository, EFChiSoSucKhoeRepository>();
builder.Services.AddScoped<ITBGmailSucKhoeRepository, EFTBGmailSucKhoeRepository>();

builder.Services.AddHostedService<WebsiteSmartHealthHome.Services.Middlewares.KiemTraTrangThaiOfflineService>();
builder.Services.AddScoped<GeminiService>();
builder.Services.AddScoped<HomeController>();
builder.Services.AddScoped<ChiTietCanHoController>();
builder.Services.AddScoped<ThanhToanMuaThueCanHoController>();

// SignalR
builder.Services.AddSignalR();

// CORS cho mobile app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMobileApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Large file upload
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 1024 * 1024 * 1024; // 1GB
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HomeConnect API",
        Version = "v1",
        Description = "API cho hệ thống quản lý căn hộ HomeConnect",
        Contact = new OpenApiContact { Name = "Developer", Email = "contact@example.com" }
    });

    // Hỗ trợ JWT Bearer trong Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Nhập token theo định dạng: Bearer {token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Xử lý lỗi file quá lớn (413)
app.UseStatusCodePages(async context =>
{
    if (context.HttpContext.Response.StatusCode == 413)
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsync(
            System.Text.Json.JsonSerializer.Serialize(new
            {
                thanhCong = false,
                thongDiep = "File quá lớn! Tối đa 1GB."
            })
        );
    }
});

// Seeding Admin
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ThongTinNguoiDung>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    string userName = builder.Configuration["AdminCredentials:UserName"];
    string adminEmail = builder.Configuration["AdminCredentials:Email"];
    string adminPassword = builder.Configuration["AdminCredentials:Password"];

    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var user = new ThongTinNguoiDung
        {
            UserName = userName,
            Email = adminEmail,
            HoTen = "Admin User",
            EmailConfirmed = true,
            IsSuperAdmin = true
        };
        var result = await userManager.CreateAsync(user, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Admin");
            context.KhachHang.Add(new KhachHang { TenKH = user.HoTen, UserId = user.Id });
            await context.SaveChangesAsync();
        }
    }
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseCors("AllowMobileApp");

app.UseSession();
app.UseAuthentication();
app.UseMiddleware<WebsiteSmartHealthHome.Services.Middlewares.CapNhatTrangThaiHoatDongMiddleware>();
app.UseAuthorization();

// Chuyển hướng các trang Identity cũ sang custom
app.Use(async (context, next) =>
{
    var requestPath = context.Request.Path.Value;
    if (requestPath.Equals("/Identity/Account/Manage", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/Identity/CustomAccount/QuanLyTaiKhoan");
        return;
    }
    else if (requestPath.Equals("/Identity/Account/Manage/Email", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/Identity/CustomAccount/QuanLyEmail");
        return;
    }
    else if (requestPath.Equals("/Identity/Account/Manage/ChangePassword", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/Identity/CustomAccount/DoiMatKhau");
        return;
    }
    else if (requestPath.Equals("/Identity/Account/Manage/TwoFactorAuthentication", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/Identity/CustomAccount/XacThucHaiLop");
        return;
    }
    else if (requestPath.Equals("/Identity/Account/Manage/PersonalData", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Redirect("/Identity/CustomAccount/DuLieuCaNhan");
        return;
    }
    await next();
});

// Swagger UI (chỉ bật ở Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "HomeConnect API v1");
        options.RoutePrefix = "swagger";  // Truy cập: /swagger hoặc /swagger/index.html
        // Nếu muốn Swagger ở trang chủ: options.RoutePrefix = string.Empty;
    });
}

// Endpoints
app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
    endpoints.MapControllerRoute(
        name: "Admin",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.MapHub<ChatHub>("/chatHub");
app.MapHub<ThietBiHub>("/thietBiHub");
app.MapHub<ThongBaoSucKhoeHub>("/thongBaoSucKhoeHub");

app.Run();