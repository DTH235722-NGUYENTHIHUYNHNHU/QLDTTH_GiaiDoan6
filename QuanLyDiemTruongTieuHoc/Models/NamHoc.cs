using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace QuanLyDiemTruongTieuHoc.Models
{
    public class NamHoc
    {
        [Key] //Khai bao day la khoa chinh
        public int MaNamHoc { get; set; }
        [Required] // Bat buoc phai co, khong duoc de trong
        [StringLength (20)]
        public string TenNamHoc { get; set; }
        public bool IsHienTai { get; set; }
        // Quan he 1-n: Mot nam hoc co nhieu hoc ky
        public virtual ICollection<HocKy> HocKys { get; set; }
        // Quan he 1-n: Mot nam hoc co nhieu lop
        public virtual ICollection<Lop> Lops { get; set; }
        public virtual ICollection<PhanLop> PhanLops { get; set; }


    }
}
