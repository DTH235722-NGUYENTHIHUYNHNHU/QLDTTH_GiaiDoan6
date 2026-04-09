using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class DanhGiaTongHop
    {
        [Key]
        public int MaDG { get; set; }

        [Required]
        [StringLength(20)]
        [ForeignKey("HocSinh")]
        public string MaHS { get; set; }
        public virtual HocSinh HocSinh { get; set; }

        [Required]
        [ForeignKey("HocKy")]
        public int MaHocKy { get; set; }      
        public virtual HocKy HocKy { get; set; }

        [StringLength(50)]
        public string? NangLuc { get; set; } //Tốt, Đạt, Cần cố gắng

        [StringLength(50)]
        public string? PhamChat { get; set; } // Tốt, Đạt, Cần cố gắng 

        public string? NhanXetChung { get; set; } // lời phê tổng quát của gvcn

        [StringLength(100)]
        public string? KhenThuong { get; set; } // (HSXS, Tiêu biểu,...)

        [StringLength(50)]
        public string? TrangThaiLenLop { get; set; } // Lên lớp, ở lại lớp, rèn luyện thêm
    }
}
