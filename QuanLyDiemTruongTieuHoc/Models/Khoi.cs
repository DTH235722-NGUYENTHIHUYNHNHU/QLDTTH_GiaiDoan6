using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class Khoi
    {
        [Key] // Khóa chính: 1, 2, 3, 4, 5
        public int MaKhoi { get; set; }

        [Required]
        [StringLength(20)]
        public string TenKhoi { get; set; } // VD: "Khối 1", "Khối 2"

        // Quan hệ 1-n: Một khối có nhiều lớp học (Khối 1 có lớp 1A, 1B...)
        public virtual ICollection<Lop> Lops { get; set; }

        // Quan hệ 1-n: Một khối có danh mục môn học riêng
        public virtual ICollection<MonHoc> MonHocs { get; set; }
    }
}
