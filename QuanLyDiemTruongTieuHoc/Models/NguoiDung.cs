using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaND { get; set; } // ID tự tăng

        [Required]
        [StringLength(50)]
        public string TaiKhoan { get; set; } // Tên đăng nhập (ví dụ: gv_nguyenvana)

        [Required]
        [StringLength(100)]
        public string MatKhau { get; set; } // Mật khẩu (nên để độ dài lớn để sau này mã hóa)

        [Required]
        [StringLength(20)]
        public string Role { get; set; } // "Admin", "Teacher", "Student"
        public DateTime? NgayTao { get; set; } // Ngày tạo tài khoản
        public bool TrangThai { get; set; } // true: Hoạt động, false: Bị khóa


    }
}
