using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class HocSinh
    {
        [Key]
        [StringLength(20)]
        public string MaHS { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        public bool GioiTinh { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(100)]
        public string TenPhuHuynh { get; set; }

        [StringLength(15)]
        public string SDTPhuHuynh { get; set; }

        [StringLength(50)]
        public string TrangThai { get; set; } // Đang học, Thôi học...

        // Khóa ngoại NguoiDung
        [ForeignKey("NguoiDung")]
        public int? MaND { get; set; }
        public virtual NguoiDung NguoiDung { get; set; }

        // Navigation properties
        public virtual ICollection<BangDiem> BangDiems { get; set; }
        public virtual ICollection<DanhGiaTongHop> DanhGiaTongHops { get; set; }
        // Phân lớp quản lý lịch sử qua các năm học
        public virtual ICollection<PhanLop> PhanLops { get; set; }
    }
}
