using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class Lop
    {
        [Key]
        [StringLength(20)]
        public string MaLop { get; set; } // VD: 1A1_2023 (Nên kết hợp năm học vào mã để không bị trùng)

        [Required]
        [StringLength(50)]
        public string TenLop { get; set; } // VD: "1A1"

        // Khóa ngoại nối với bảng Khoi
        [ForeignKey("Khoi")]
        public int MaKhoi { get; set; }
        public virtual Khoi Khoi { get; set; }

        // Khóa ngoại nối với bảng NamHoc
        [ForeignKey("NamHoc")]
        public int MaNamHoc { get; set; }
        public virtual NamHoc NamHoc { get; set; }

        // Khóa ngoại nối với bảng GiaoVien (Để biết ai là GV Chủ nhiệm)
        [StringLength(20)]
        [ForeignKey("GiaoVienChuNhiem")]
        public string MaGVCN { get; set; }
        public virtual GiaoVien GiaoVienChuNhiem { get; set; }

        public virtual ICollection<PhanLop> PhanLops { get; set; }
        public virtual ICollection<PhanCongGiangDay> PhanCongGiangDays { get; set; }
    }
}
