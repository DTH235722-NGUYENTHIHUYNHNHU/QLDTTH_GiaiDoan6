using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Models
{
    public class Role
    {
        public int RoleID { get; set; }
        public string TenRole { get; set; }

        public virtual ICollection<TaiKhoan> TaiKhoans { get; set; }
    }
}
