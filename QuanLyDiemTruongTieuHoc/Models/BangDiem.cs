using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace QuanLyDiemTruongTieuHoc.Models
{
    public class BangDiem
    {
        public int BangDiemID { get; set; }
        public int HocSinhID { get; set; }
        public HocSinh HocSinh { get; set; }

        public int MonHocID { get; set; }
        public MonHoc MonHoc { get; set; }

        [Range(0, 10)]
        public double Diem { get; set; }
        public int HocKy { get; set; }
        public int NamHoc { get; set; }
    }

}
