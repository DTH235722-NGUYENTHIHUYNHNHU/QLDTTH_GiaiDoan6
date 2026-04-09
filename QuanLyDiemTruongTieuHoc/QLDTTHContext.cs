using Microsoft.EntityFrameworkCore;
using QuanLyDiemTruongTieuHoc.Models;
using System;

namespace QuanLyDiemTruongTieuHoc
{
    public class QLDTTHContext : DbContext
    {
        public DbSet<NamHoc> NamHocs { get; set; }
        public DbSet<HocKy> HocKys { get; set; }
        public DbSet<Khoi> Khois { get; set; } 
        public DbSet<MonHoc> MonHocs { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; } 
        public DbSet<GiaoVien> GiaoViens { get; set; }
        public DbSet<Lop> Lops { get; set; }
        public DbSet<HocSinh> HocSinhs { get; set; }
        public DbSet<BangDiem> BangDiems { get; set; }
        public DbSet<DanhGiaTongHop> DanhGiaTongHops { get; set; }
        public DbSet<PhanLop> PhanLops { get; set; }
        public DbSet<PhanCongGiangDay> PhanCongGiangDays { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Giữ nguyên Server SQLEXPRESS của bạn
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;
                  Database=QLDTTH;
                  Trusted_Connection=True;
                  TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình bảng PhanLop: Khóa chính chỉ có MaHS và MaNamHoc
            // Một học sinh chỉ thuộc 1 lớp trong 1 năm học
            modelBuilder.Entity<PhanLop>(e => {
                // 1. Khai báo khóa chính 2 cột (Chặn việc 1 HS ở 2 lớp cùng 1 năm)
                e.HasKey(pl => new { pl.MaHS, pl.MaNamHoc });

                // 2. Ép EF dùng đúng cột MaHS (Trị lỗi sinh thêm HocSinhMaHS)
                e.HasOne(pl => pl.HocSinh)
                    .WithMany(hs => hs.PhanLops) // Đảm bảo bên class HocSinh có ICollection<PhanLop> PhanLops
                    .HasForeignKey(pl => pl.MaHS)
                    .OnDelete(DeleteBehavior.Restrict);

                // 3. Ép EF dùng đúng cột MaNamHoc (Trị lỗi sinh thêm MaNamHoc1)
                e.HasOne(pl => pl.NamHoc)
                    .WithMany(nh => nh.PhanLops)
                    .HasForeignKey(pl => pl.MaNamHoc)
                    .OnDelete(DeleteBehavior.Restrict);

                // 4. Ép EF dùng đúng cột MaLop
                e.HasOne(pl => pl.Lop)
                    .WithMany(l => l.PhanLops)
                    .HasForeignKey(pl => pl.MaLop)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // 2. Cấu hình bảng NguoiDung: Tài khoản không được trùng
            modelBuilder.Entity<NguoiDung>()
                .HasIndex(n => n.TaiKhoan)
                .IsUnique();

            // 3. Cấu hình bảng BangDiem: Đảm bảo không nhập trùng điểm cho cùng 1 môn/kỳ/năm
            modelBuilder.Entity<BangDiem>(e =>
            {
                e.HasIndex(b => new { b.MaHS, b.MaMon, b.MaHocKy }).IsUnique();

                e.HasOne(b => b.HocSinh)
                    .WithMany(hs => hs.BangDiems)
                    .HasForeignKey(b => b.MaHS)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(b => b.MonHoc)
                    .WithMany(m => m.BangDiems)
                    .HasForeignKey(b => b.MaMon)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(b => b.HocKy)
                    .WithMany(hk => hk.BangDiems)
                    .HasForeignKey(b => b.MaHocKy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // 4. Thiết lập quan hệ khóa ngoại (Mẫu cho bảng Lop)
            modelBuilder.Entity<Lop>(e =>
            {
                e.HasOne(l => l.Khoi)
                    .WithMany(k => k.Lops)
                    .HasForeignKey(l => l.MaKhoi)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(l => l.NamHoc)
                    .WithMany(nh => nh.Lops)
                    .HasForeignKey(l => l.MaNamHoc)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(l => l.GiaoVienChuNhiem)
                    .WithMany(gv => gv.Lops)
                    .HasForeignKey(l => l.MaGVCN)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(l => new { l.TenLop, l.MaNamHoc }).IsUnique();
            });

            modelBuilder.Entity<PhanCongGiangDay>(e =>
            {
                e.HasIndex(pc => new { pc.MaLop, pc.MaMon, pc.MaHocKy }).IsUnique();

                e.HasOne(pc => pc.GiaoVien)
                    .WithMany(gv => gv.PhanCongGiangDays)
                    .HasForeignKey(pc => pc.MaGV)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(pc => pc.Lop)
                    .WithMany(l => l.PhanCongGiangDays)
                    .HasForeignKey(pc => pc.MaLop)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(pc => pc.MonHoc)
                    .WithMany(m => m.PhanCongGiangDays)
                    .HasForeignKey(pc => pc.MaMon)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(pc => pc.HocKy)
                    .WithMany(hk => hk.PhanCongGiangDays)
                    .HasForeignKey(pc => pc.MaHocKy)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            // một học sinh trong một học kỳ chỉ nên có 1 đánh giá tổng hợp
            modelBuilder.Entity<DanhGiaTongHop>(e =>
            {
                e.HasIndex(dg => new { dg.MaHS, dg.MaHocKy }).IsUnique();

                e.HasOne(dg => dg.HocSinh)
                    .WithMany(hs => hs.DanhGiaTongHops)
                    .HasForeignKey(dg => dg.MaHS)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(dg => dg.HocKy)
                    .WithMany()
                    .HasForeignKey(dg => dg.MaHocKy)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            // chống trùng học kỳ
            modelBuilder.Entity<HocKy>()
                .HasIndex(hk => new { hk.TenHocKy, hk.MaNamHoc })
                .IsUnique();
        }
    }
}
