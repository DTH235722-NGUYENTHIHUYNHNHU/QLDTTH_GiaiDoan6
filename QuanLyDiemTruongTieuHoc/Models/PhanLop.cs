using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class PhanLop
    {
        // Khóa chính hỗn hợp (Composite Key): MaHS + MaNamHoc
        // Đảm bảo 1 học sinh chỉ có thể ở duy nhất 1 lớp trong 1 năm học

        [StringLength(20)]
        [ForeignKey("HocSinh")]
        public string MaHS { get; set; }
        public virtual HocSinh HocSinh { get; set; }

        [ForeignKey("NamHoc")]
        public int MaNamHoc { get; set; }
        public virtual NamHoc NamHoc { get; set; }

        // Khóa ngoại liên kết tới lớp cụ thể của năm đó
        [Required]
        [StringLength(20)]
        [ForeignKey("Lop")]
        public string MaLop { get; set; }
        public virtual Lop Lop { get; set; }

        [StringLength(200)]
        public string? GhiChu { get; set; } // Ví dụ: "Học sinh mới", "Lưu ban", "Chuyển lớp"

        
    }

}
