using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class MonHoc
    {
        public int MonHocID { get; set; }
        public string MaMon { get; set; }
        public string TenMon { get; set; }

        public ICollection<BangDiem> BangDiems { get; set; } = new List<BangDiem>();
    }
}
