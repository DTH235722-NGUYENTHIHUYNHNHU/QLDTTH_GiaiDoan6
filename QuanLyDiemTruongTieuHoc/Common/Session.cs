using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Common
{
    public class Session
    {
        public static int MaND { get; set; }
        public static string TenDangNhap { get; set; }
        public static string Role { get; set; }
        public static bool DaDangNhap { get; set; }

        public static void Clear()
        {
            MaND = 0;
            TenDangNhap = string.Empty;
            Role = string.Empty;
            DaDangNhap = false;
        }
    }
}
