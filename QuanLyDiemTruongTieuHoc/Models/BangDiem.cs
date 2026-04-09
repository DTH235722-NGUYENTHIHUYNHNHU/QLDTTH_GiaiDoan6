using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace QuanLyDiemTruongTieuHoc.Models
{
    public class BangDiem
    {
        [Key]
        public int MaDiem { get; set; } // khoa chinh tu tang

        [Required]
        [StringLength(20)]
        [ForeignKey("HocSinh")]
        public string MaHS { get; set; }
        public virtual HocSinh HocSinh { get; set; }

        [Required]
        [StringLength(10)]
        [ForeignKey("MonHoc")]
        public string MaMon { get; set; }
        public virtual MonHoc MonHoc { get; set; }

        [Required]
        [ForeignKey("HocKy")]
        public int MaHocKy { get; set; }
        public virtual HocKy HocKy { get; set; }

        public double? DiemGiuaKy { get; set; }
        public double? DiemCuoiKy { get; set; }

        [StringLength(5)]
        public string? MucDanhGia { get; set; } // T, H, C

        public string? NhanXetRieng { get; set; } // Lời phê của gvbm 
    }

}
