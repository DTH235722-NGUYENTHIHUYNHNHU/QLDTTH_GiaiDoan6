using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class GiaoVien
    {
        [Key]
        [StringLength(20)]
        public string MaGV { get; set; } // Mã định danh: GV001, GV002...

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        public bool GioiTinh { get; set; } // true: Nam, false: Nữ

        [StringLength(15)]
        public string SDT { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(100)]
        public string TrinhDo { get; set; } // Đại học, Cao đẳng, Thạc sĩ...

        [StringLength(100)]
        public string ChuyenMon { get; set; } // GV chủ nhiệm, GV Tiếng Anh, GV Mỹ thuật...

        // Khóa ngoại nối với bảng NguoiDung để đăng nhập
        [ForeignKey("NguoiDung")]
        public int? MaND { get; set; }
        public virtual NguoiDung NguoiDung { get; set; }

        // Quan hệ: Một giáo viên có thể chủ nhiệm nhiều lớp (qua các năm khác nhau)
        public virtual ICollection<Lop> Lops { get; set; }

        public virtual ICollection<PhanCongGiangDay> PhanCongGiangDays { get; set; } 
    }
}
