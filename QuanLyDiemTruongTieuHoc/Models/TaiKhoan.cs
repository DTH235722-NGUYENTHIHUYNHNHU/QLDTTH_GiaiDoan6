using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class TaiKhoan
    {
        public int TaiKhoanID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int RoleID { get; set; }
        public virtual Role Role { get; set; }
        public int? GiaoVienID { get; set; }
        public virtual GiaoVien GiaoVien { get; set; }

        public int? HocSinhID { get; set; }
        public virtual HocSinh HocSinh { get; set; }


    }
}
