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

        // Khóa ngoại
        public int LopID { get; set; }
        public Lop Lop { get; set; }

        public ICollection<BangDiem> BangDiems { get; set; }
    }
}
