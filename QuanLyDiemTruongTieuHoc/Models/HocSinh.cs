using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class HocSinh
    {
        public int HocSinhID { get; set; }
        public string MaHS { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public int LopID { get; set; }
        public Lop Lop { get; set; }
        public int? TaiKhoanID { get; set; } 
        public virtual TaiKhoan TaiKhoan { get; set; } 


        public ICollection<BangDiem> BangDiems { get; set; } = new List<BangDiem>();
    }
}
