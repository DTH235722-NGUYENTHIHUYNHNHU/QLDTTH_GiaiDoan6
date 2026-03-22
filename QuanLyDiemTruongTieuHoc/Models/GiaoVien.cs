using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class GiaoVien
    {
        public int GiaoVienID { get; set; }
        public string HoTen { get; set; } = "";
        public string DienThoai { get; set; } = "";

        public int MonHocID { get; set; }
        public virtual MonHoc MonHoc { get; set; } = null!;
        public int? TaiKhoanID { get; set; } 
        public virtual TaiKhoan TaiKhoan { get; set; } 

        public virtual ICollection<Lop> Lops { get; set; } = new List<Lop>();
    }
}
