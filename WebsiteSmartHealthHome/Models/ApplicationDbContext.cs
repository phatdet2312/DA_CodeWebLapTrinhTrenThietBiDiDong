using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using WebsiteSmartHealthHome.Models.NguoiDung;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations;

using WebsiteSmartHealthHome.Models.QuanLyBanner;
using WebsiteSmartHealthHome.Models.QuanLyNhanVien;
using WebsiteSmartHealthHome.Models.QuanLyKhachHang;
using WebsiteSmartHealthHome.Models.QuanLyTrangThai;
using WebsiteSmartHealthHome.Models.QuanLyPTTT;
using WebsiteSmartHealthHome.Models.QuanLyCanHo;
using System.Security.Cryptography;
using WebsiteSmartHealthHome.Models.QuanLyBDS;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ChiTietNoiThat;
using WebsiteSmartHealthHome.Models.QuanLyBDS.ViTriCanHo;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo;
using WebsiteSmartHealthHome.Models.QuanLyHopDong;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.PhanLoai;
using WebsiteSmartHealthHome.Models.QuanLyHopDong.HoaDonHopDong;
using WebsiteSmartHealthHome.Models.QuanLyTTTT_MucTT;
using WebsiteSmartHealthHome.Models.QuanLyChat;
using WebsiteSmartHealthHome.Models.QuanLyBanBe;
using WebsiteSmartHealthHome.Models.QuanLyDichVu;
using WebsiteSmartHealthHome.Models.QuanLyBDS.BenTrongCanHo.ThietBiThongMinh;
using WebsiteSmartHealthHome.Models.QuanLySucKhoe;
using WebsiteSmartHealthHome.Models.QuanLyLich;


public class ApplicationDbContext : IdentityDbContext<ThongTinNguoiDung>
{
    public
   ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
   base(options)
    {
    }
  
    public DbSet<KhachHang> KhachHang { get; set; }
    public DbSet<PTTT> PTTT { get; set; }
    public DbSet<TrangThai> TrangThai { get; set; }
    public DbSet<MaXacThuc> MaXacThuc { get; set; } 
    public DbSet<NhanVien> NhanVien { get; set; }
    public DbSet<VaiTroNhanVien> VaiTroNhanVien { get; set; } 
    public DbSet<BannerQuangCao> BannerQuangCao { get; set; }
    public DbSet<GmailThongBao> GmailThongBao { get; set; }

    public DbSet<CanHo> CanHo { get; set; }
    public DbSet<DSA_CanHo> DSA_CanHo { get; set; }
    public DbSet<Tang> Tang { get; set; }
    public DbSet<ToaNha> ToaNha { get; set; }
    public DbSet<Phong> Phong { get; set; }
    public DbSet<DSA_Phong> DSA_Phong { get; set; }
    public DbSet<DanhMucNoiThat> DanhMucNoiThat { get; set; }
    public DbSet<NoiThat> NoiThat { get; set; }
    public DbSet<DSA_NoiThat> DSA_NoiThat { get; set; }
    public DbSet<HienTrang> HienTrang { get; set; }
    public DbSet<CT_NoiThat> CT_NoiThat { get; set; }
    public DbSet<LoaiThietBi> LoaiThietBi { get; set; }

    public DbSet<CT_ThietBi> CT_ThietBi { get; set; }


    public DbSet<HopDong> HopDong { get; set; }
    public DbSet<TBGmailHD> TBGmailHD { get; set; }
    public DbSet<VaiTroHD> VaiTroHD { get; set; }
    public DbSet<LoaiHopDong> LoaiHopDong { get; set; }
    public DbSet<KyTT> KyTT { get; set; }
    public DbSet<CT_ThanhToan> CT_ThanhToan { get; set; }


    public DbSet<LoaiTTHD> LoaiTTHD { get; set; }
    public DbSet<HD_HopDong> HD_HopDong { get; set; }
    public DbSet<CT_HDHD> CT_HDHD { get; set; }
    public DbSet<LS_TTHDHD> LS_TTHDHD { get; set; }
    public DbSet<TB_GmailHDHD> TB_GmailHDHD { get; set; }
    public DbSet<DSA_HopDong> DSA_HopDong { get; set; }

    public DbSet<TTTTvaMucTT> TTTTvaMucTT { get; set; }

    public DbSet<DichVu> DichVu { get; set; }
    public DbSet<Ky> Ky { get; set; }
    public DbSet<CT_DichVu> CT_DichVu { get; set; }
    public DbSet<HD_DichVu> HD_DichVu { get; set; }
    public DbSet<CT_HDDV> CT_HDDV { get; set; }
    public DbSet<LS_TTHDDV> LS_TTHDDV { get; set; }
    public DbSet<TBGmailHDDV> TBGmailHDDV { get; set; }



    //-------------------------------------------y>
    public DbSet<LapChat> LapChat { get; set; }
    public DbSet<CT_LapChat> CT_LapChat { get; set; }
    public DbSet<FileChat> FileChat { get; set; }
    public DbSet<LS_TaiFile> LS_TaiFile { get; set; }
    public DbSet<TinNhan> TinNhan { get; set; }
    //-------------------------------------------y>
    public DbSet<BanBe> BanBe { get; set; }

    //-----------------------------------------------
    public DbSet<ChiSoSucKhoe> ChiSoSucKhoe { get; set; }
    public DbSet<TBGmailSucKhoe> TBGmailSucKhoe { get; set; }


    //-------------------------------------------------
    public DbSet<Lich> Lich { get; set; }
    public DbSet<SuKien> SuKien { get; set; }
    public DbSet<NhacNhoThongBaoThong> NhacNhoThongBaoThong { get; set; }
    public DbSet<CT_NguoiThamGia> CT_NguoiThamGia { get; set; }





    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        //cấu hình căn hộ
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CanHo>()
        .HasOne(ch => ch.HienTrang)//1 căn hộ có 1 hiện trạng
        .WithMany(ht =>ht.CanHos)  // 1 HienTrang có nhiều CanHo
        .HasForeignKey(ch => ch.MaHienTrang)
        .OnDelete(DeleteBehavior.SetNull);  // Set null khi xóa HienTrang





        modelBuilder.Entity<BanBe>()
        .HasKey(b => new { b.MaKHGui, b.MaKHNhan });



        //////////////////////Hóa đơn hợp đồng/////////////////////////////
        //cấu hình căn hộ


        modelBuilder.Entity<HopDong>()
        .HasOne(HD => HD.NhanVien)//1 hợp thuộc 1 nhan viên
        .WithMany(NV => NV.HopDongs)  // 1 nhân viên quản lý nhiều hopdong
        .HasForeignKey(HD => HD.MaNV)//mÃ NHÂN VIÊN LÀ KHÓA NGOẠI
        .OnDelete(DeleteBehavior.NoAction);  // Set null sau tạm thời giữ
        
        modelBuilder.Entity<LS_TTHDHD>()//1-n và set null khi xóa trạng thái
        .HasOne(ls => ls.TrangThai)//1 lịch sử thuộc 1 trạng thái
        .WithMany(tt => tt.LS_TTHDHDs)  // 1 trạng thái có nhiều lịch sử
        .HasForeignKey(ls => ls.MaTT)//Khóa ngoại
        .OnDelete(DeleteBehavior.SetNull);  // Set null MaTT khi xóa trạng thái

        modelBuilder.Entity<HD_HopDong>()//1-n và set null khi xóa HopDong
       .HasOne(TT => TT.HopDong)//1 hóa dơn thanh toán hợp đồng thuộc 1 hợp đồng
       .WithMany(hd => hd.HD_HopDongs)  // 1 hopdong có nhiều Hóa đơn thanh toán hợp đồng
       .HasForeignKey(ls => ls.MaHopDong)//Khóa ngoại
       .OnDelete(DeleteBehavior.SetNull);  // Set null MaTT khi xóa hộp đồng

        modelBuilder.Entity<HD_HopDong>()//1-n và set null khi xóa PTTT
       .HasOne(TT => TT.PTTT)//1 hóa dơn thanh toán hợp đồng CÓ 1 PHƯƠNG THỨC THANH TOÁN
       .WithMany(hd => hd.HD_HopDongs)  // 1 pttt có nhiều Hóa đơn thanh toán hợp đồng
       .HasForeignKey(ls => ls.MaPT)//Khóa ngoại
       .OnDelete(DeleteBehavior.SetNull);  // Set null MaTT khi xóa phương thức thanh toán



        //////////////////
        ///
        modelBuilder.Entity<BanBe>()
        .HasOne(b => b.KhachHangGui)
        .WithMany()
        .HasForeignKey(b => b.MaKHGui)
        .OnDelete(DeleteBehavior.NoAction); // tắt cascade xử lý thủ công

        modelBuilder.Entity<BanBe>()
            .HasOne(b => b.KhachHangNhan)
            .WithMany()
            .HasForeignKey(b => b.MaKHNhan)
            .OnDelete(DeleteBehavior.NoAction); // tắt cascade xử lý thủ cônmg

        //////////////////////              /////////////////////////////
        ///





        // Cấu hình quan hệ cho NhanVien
        modelBuilder.Entity<NhanVien>()
            .HasOne(nv => nv.User)
            .WithMany()
            .HasForeignKey(nv => nv.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Cấu hình quan hệ cho VaiTroNhanVien
        modelBuilder.Entity<VaiTroNhanVien>()
            .HasOne(vt => vt.NhanVien)
            .WithMany()
            .HasForeignKey(vt => vt.MaNV)
            .OnDelete(DeleteBehavior.Cascade);



        //////////////////
        ///
        modelBuilder.Entity<CT_NguoiThamGia>()
        .HasOne(b => b.KhachHang)
        .WithMany()
        .HasForeignKey(b => b.MaKH)
        .OnDelete(DeleteBehavior.NoAction); // tắt cascade xử lý thủ công

    }

}