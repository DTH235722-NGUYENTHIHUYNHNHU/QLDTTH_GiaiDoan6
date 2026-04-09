using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class MonHoc
    {
        [Key]
        [StringLength(10)] 
        public string MaMon { get; set; }   //  TOAN1, TVIET2...

        [Required]
        [StringLength(100)]
        public string TenMon { get; set; } // "Toán", "Tiếng Việt"

        [ForeignKey("Khoi")]
        public int MaKhoi { get; set; } // 1, 2, 3, 4, 5
        public virtual Khoi Khoi { get; set; }

        // 0: Chấm điểm (1-10), 1: Nhận xét (T, H, C)
        public int LoaiMon { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; } // "Môn bắt buộc", "Môn tự chọn"

        public virtual ICollection<BangDiem> BangDiems { get; set; }
        public virtual ICollection<PhanCongGiangDay> PhanCongGiangDays { get; set; } 
    }

}
