using Microsoft.EntityFrameworkCore;
using QuanLyDiemTruongTieuHoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc
{
    public class QLDTTHContext : DbContext
    {
        public DbSet<Lop> Lops { get; set; }
        public DbSet<HocSinh> HocSinhs { get; set; }
        public DbSet<MonHoc> MonHocs { get; set; }
        public DbSet<BangDiem> BangDiems { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<GiaoVien> GiaoViens { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;
                  Database=QLDTTH;
                  Trusted_Connection=True;
                  TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BangDiem>()
                .HasIndex(b => new { b.HocSinhID, b.MonHocID, b.HocKy, b.NamHoc })
                .IsUnique();
        }
    
    }
}
