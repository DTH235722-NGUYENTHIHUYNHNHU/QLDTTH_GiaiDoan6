using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace QuanLyDiemTruongTieuHoc.Models
{
    public class HocKy
    {
        [Key] 
        public int MaHocKy { get; set; } // Khoa chinh (1, 2, 3,...)
        [Required]
        [StringLength(50)]
        public string TenHocKy { get; set; } // Ten hoc ky (Hoc ky 1, Hoc ky 2,...)
                                             // Khoa ngoai voi bang NamHoc 
        [ForeignKey("NamHoc")]
        public int MaNamHoc { get; set; }
        public virtual NamHoc NamHoc { get; set; }

        public DateTime? TuNgay { get; set; } // Ngay bat dau ky hoc
        public DateTime? DenNgay { get; set; } // Ngay ket thuc ky hoc
        // Quan he 1-n: Mot hoc ky co nhieu ban ghi diem
        public virtual ICollection<BangDiem> BangDiems { get; set; }
        public virtual ICollection<PhanCongGiangDay> PhanCongGiangDays { get; set; }

    }
}
