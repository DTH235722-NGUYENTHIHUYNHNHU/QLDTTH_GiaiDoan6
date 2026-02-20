using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class BangDiem
    {
        public int HocSinhID { get; set; }
        public HocSinh HocSinh { get; set; }

        public int MonHocID { get; set; }
        public MonHoc MonHoc { get; set; }

        public double Diem { get; set; }
    }
}
