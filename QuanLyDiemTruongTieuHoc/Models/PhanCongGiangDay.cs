using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class PhanCongGiangDay
    {
        [Key]
        public int MaPC { get; set; }

        [Required]
        [StringLength(20)]
        [ForeignKey("GiaoVien")]
        public string MaGV { get; set; }
        public virtual GiaoVien GiaoVien { get; set; }

        [Required]
        [StringLength(20)]
        [ForeignKey("Lop")]
        public string MaLop { get; set; }
        public virtual Lop Lop { get; set; }

        [Required]
        [StringLength(10)]
        [ForeignKey("MonHoc")]
        public string MaMon { get; set; }
        public virtual MonHoc MonHoc { get; set; }

        [Required]

        [ForeignKey("HocKy")]
        public int MaHocKy { get; set; }
        public virtual HocKy HocKy { get; set; }

        [StringLength(200)]
        public string? GhiChu { get; set; }

        public bool TrangThai { get; set; } = true;
    }

}
