using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using WebBanDoDienTu.Models;

namespace WebBanDoDienTu.Data
{
	public class WebDbContext : DbContext
	{
		public WebDbContext()
		{
		}

		//public WebDbContext() 
		//{
		//}

		public WebDbContext(DbContextOptions<WebDbContext> options) : base(options) { }
		//public WebDbContext() : base() { }	
		public DbSet<NhanVien> NhanViens { get; set; }
		public DbSet<HoaDon> HoaDons { get; set; }
		public DbSet<KhachHang> KhachHangs { get; set; }
		public DbSet<NguoiDung> NguoiDungs { get; set; }
		public DbSet<AnhChiTietSanPham> AnhChiTietSanPhams { get; set; }
		public DbSet<ChatLieu> ChatLieus { get; set; }
		public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
		public DbSet<ChiTietSanPham> ChiTietSanPhams { get; set; }
		public DbSet<DanhMucSanPham> DanhMucSanPhams { get; set; }
		public DbSet<HangSanXuat> HangSanXuats { get; set; }
		public DbSet<KichThuoc> KichThuocs { get; set; }
		public DbSet<LoaiDacTinh> LoaiDacTinhs { get; set; }
		public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
		public DbSet<MauSac> MauSacs { get; set; }
		public DbSet<ThongTinChiTietSp> ThongTinChiTietSps { get; set; }
		public DbSet<AnhSanPham> AnhSanPhams { get; set; }
		public DbSet<Comment> Comments { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
			//modelBuilder.Entity<DanhMucSanPham>()
			//	.Property(p => p.GioiThieuSanPham)
			//	.HasMaxLength(3000);

			modelBuilder.Entity<KhachHang>()
				.HasKey(e => e.MaKhachHang); 

			modelBuilder.Entity<NhanVien>()
				.HasKey(e => e.MaNhanVien);

			modelBuilder.Entity<HoaDon>()
				.HasKey(e => e.MaHoaDon); 

			modelBuilder.Entity<NguoiDung>()
				.HasKey(e => e.UserName);

			modelBuilder.Entity<DanhMucSanPham>()
				.HasKey(a => a.MaSP);

			modelBuilder.Entity<ThongTinChiTietSp>()
				.HasKey(e => e.MaThongTin);

			modelBuilder.Entity<ChatLieu>()
				.HasKey(a => a.MaChatLieu);

			modelBuilder.Entity<LoaiSanPham>()
				.HasKey(a => a.MaLoaiSp);

			modelBuilder.Entity<LoaiDacTinh>()
				.HasKey(a => a.MaDT);

			modelBuilder.Entity<HangSanXuat>()
				.HasKey(a => a.MaHangSX);

			modelBuilder.Entity<ChiTietHoaDon>()
				.HasKey(p => new { p.MaHoaDon, p.MaChiTietSanPham });

			modelBuilder.Entity<ChiTietSanPham>()
				.HasKey(p => p.MaChiTietSanPham);

			modelBuilder.Entity<MauSac>()
				.HasKey(p => p.MaMauSac);

			modelBuilder.Entity<KichThuoc>()
				.HasKey(p => p.MaKichThuocSP);

			modelBuilder.Entity<AnhChiTietSanPham>()
				.HasKey(p => p.TenFileAnh);

			modelBuilder.Entity<AnhSanPham>()
				.HasKey(p => p.IDFileAnh);

			modelBuilder.Entity<Comment>()
				.HasKey(p => p.IdComment);
			modelBuilder.Entity<DanhMucSanPham>()
				.Property(d => d.NgayChinhSua)
                 .HasDefaultValueSql("CURRENT_TIMESTAMP");

            modelBuilder.Entity<DanhMucSanPham>()
                .Property(d => d.NgayDang)
                 .HasDefaultValueSql("CURRENT_TIMESTAMP");

            modelBuilder.Entity<KhachHang>()
				.HasOne(d => d.NguoiDungs)
				.WithMany(p => p.KhachHangs)
				.HasForeignKey(e => e.UserName);

			modelBuilder.Entity<NhanVien>()
				.HasOne(d => d.NguoiDung)
				.WithMany(p => p.NhanViens)
				.HasForeignKey(e => e.UserName);

			modelBuilder.Entity<HoaDon>()
				.HasOne(d => d.KhachHangs)
				.WithMany(p => p.HoaDons)
				.HasForeignKey(e => e.MaKhachHang)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<ThongTinChiTietSp>()
				.HasOne(d =>d.DanhMucSanPham)
				.WithMany(p => p.ThongTinChiTietSps)
				.HasForeignKey(e => e.MaSP)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDon>()
				.HasOne(d => d.NhanViens)
				.WithMany(p => p.HoaDons)
				.HasForeignKey(e => e.MaNhanVien)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DanhMucSanPham>()
				.HasOne(d => d.ChatLieu)
				.WithMany(p => p.DanhMucSanPhams)
				.HasForeignKey(e => e.MaChatLieu)
				.OnDelete(DeleteBehavior.Restrict);
			modelBuilder.Entity<DanhMucSanPham>()
				.HasOne(d => d.LoaiSanPham)
				.WithMany(p => p.DanhMucSanPhams)
				.HasForeignKey(e => e.MaLoaiSp)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DanhMucSanPham>()
				.HasOne(d => d.LoaiDacTinh)
				.WithMany(p => p.DanhMucSanPhams)
				.HasForeignKey(e => e.MaDT)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DanhMucSanPham>()
				.HasOne(d => d.HangSanXuat)
				.WithMany(p => p.DanhMucSanPhams)
				.HasForeignKey(e => e.MaHangSX)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<AnhSanPham>()
				.HasOne(d => d.DanhMucSanPham)
				.WithMany(p => p.AnhSanPhams)
				.HasForeignKey(e => e.MaSP)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<AnhChiTietSanPham>()
				.HasOne(d => d.ChiTietSanPham)
				.WithMany(p => p.AnhChiTietSanPhams)
				.HasForeignKey(e => e.MaChiTietSanPham)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Comment>()
				.HasOne(d=>d.ChiTietSanPham)
				.WithMany(p=>p.Comments)
				.HasForeignKey(e => e.MaChiTietSanPham)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comment>()
                .HasOne(d => d.NguoiDung)
                .WithMany(p => p.Comments)
                .HasForeignKey(e => e.UserName)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ChiTietHoaDon>()
				.HasOne(d => d.HoaDon)
				.WithMany(p => p.ChiTietHoaDons)
				.HasForeignKey(e => e.MaHoaDon);

			modelBuilder.Entity<ChiTietHoaDon>()
				.HasOne(d => d.ChiTietSanPham)
				.WithMany(p => p.ChiTietHoaDons)
				.HasForeignKey(e => e.MaChiTietSanPham);

			modelBuilder.Entity<ChiTietSanPham>()
				.HasOne(d => d.DanhMucSanPham)
				.WithMany(p => p.ChiTietSanPhams)
				.HasForeignKey(e => e.MaSP)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<ChiTietSanPham>()
				.HasOne(d => d.KichThuoc)
				.WithMany(p => p.ChiTietSanPhams)
				.HasForeignKey(e => e.MaKhichThuoc)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<ChiTietSanPham>()
				.HasOne(d => d.MauSacs)
				.WithMany(p => p.ChiTietSanPhams)
				.HasForeignKey(e => e.MaMauSac)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
