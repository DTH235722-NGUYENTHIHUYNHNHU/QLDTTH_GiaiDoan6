using QuanLyDiemTruongTieuHoc.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace QuanLyDiemTruongTieuHoc.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private string BamMatKhauSHA256(string matKhau)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.Unicode.GetBytes(matKhau);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("X2")); // HEX in hoa, khớp với SQL CONVERT(..., 2)
                }

                return sb.ToString();
            }
        }
        private void DangNhap()
        {
            // Lấy dữ liệu từ 2 ô nhập và xóa khoảng trắng thừa
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            // Kiểm tra ô nhập có trống hay không, nếu trống thì hiển thị thông báo và đặt con trỏ vào ô đó
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                lblThongBao.Text = "Vui lòng nhập tên đăng nhập.";
                txtTenDangNhap.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(matKhau))
            {
                lblThongBao.Text = "Vui lòng nhập mật khẩu.";
                txtMatKhau.Focus();
                return;
            }
            try
            {
                // Tạo kết nối làm việc với db thông qua DbContext
                using (var db = new QLDTTHContext())
                {
                    //tìm ND theo tài khoản, tìm thấy trả về bản ghi đầu, k thấy trả về null
                    var NguoiDung = db.NguoiDungs.FirstOrDefault(nd => nd.TaiKhoan == tenDangNhap);
                   

                    // nếu k tìm thấy tài khoản
                    if ( NguoiDung == null)
                    {
                        lblThongBao.Text = "Tài khoản không tồn tại.";
                        txtTenDangNhap.Focus();
                        txtTenDangNhap.SelectAll(); // bôi đen toàn bộ tài khoản để nhập lại
                        return;
                    }
                    // nếu tài khoản có tồn tại nhưng đang bị khóa
                    if(NguoiDung.TrangThai == false )
                     {
                        lblThongBao.Text = "Tài khoản đã bị khóa.";
                        return;
                    }
                    // băm mật khẩu người dùng nhập vào rồi mới so sánh với DB
                    string matKhauDaBam = BamMatKhauSHA256(matKhau);
                    

                    if (NguoiDung.MatKhau != matKhauDaBam)
                    {
                        lblThongBao.Text = "Mật khẩu không đúng.";
                        txtMatKhau.Focus();
                        txtMatKhau.SelectAll(); // bôi đen toàn bộ mật khẩu để nhập lại
                        return;
                    }
                    // nếu đăng nhập thành công, lưu thông tin người dùng vào Session
                    Session.MaND = NguoiDung.MaND;
                    Session.TenDangNhap = NguoiDung.TaiKhoan;
                    Session.Role = NguoiDung.Role;
                    Session.DaDangNhap = true;

                    frmMain f = new frmMain();
                    f.Show();

                    this.Hide();
                    // ra khỏi using thì db tự giải phóng tài nguyên/kết nối

                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Đã có lỗi xảy ra khi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void chkHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if(chkHienThiMatKhau.Checked == true)
            {
                txtMatKhau.UseSystemPasswordChar = false; //hiện mật khẩu
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true; //ẩn mật khẩu
            }
        }

       
    }
      
    
}
