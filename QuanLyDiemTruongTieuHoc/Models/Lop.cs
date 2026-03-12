using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class Lop
    {
        public int LopID { get; set; }
        public string TenLop { get; set; }
        public int? GiaoVienChuNhiemID { get; set; }
        public GiaoVien? GiaoVienChuNhiem { get; set; }

        public ICollection<HocSinh> HocSinhs { get; set; } = new List<HocSinh>();
    }
}
