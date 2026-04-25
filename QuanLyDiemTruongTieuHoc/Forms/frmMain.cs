using QuanLyDiemTruongTieuHoc.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDiemTruongTieuHoc.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // 1. ĐỔI MÀU mnu: Dùng màu xanh sáng (Bright Blue) cho bớt nặng nề
            Color mnuBlue = Color.FromArgb(52, 152, 219);
            if (this.menuStrip1 != null)
            {
                this.menuStrip1.BackColor = mnuBlue;
                this.menuStrip1.ForeColor = Color.White;
                this.menuStrip1.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                // Chỉnh lại Padding để chữ nằm giữa thanh (Trên 10, Dưới 10)
                this.menuStrip1.Padding = new Padding(6, 10, 0, 10);
                this.menuStrip1.AutoSize = false;
                this.menuStrip1.Height = 45; // Ép độ cao cho thanh mnu nhìn sang hơn
            }

            // 2. ĐỔI MÀU THANH TRẠNG THÁI: Tăng độ đậm để không bị "trắng nhách"
            if (statusStrip1 != null)
            {
                // Màu xanh pastel đậm hơn chút, cùng tông với mnu
                statusStrip1.BackColor = Color.FromArgb(189, 224, 254);
                statusStrip1.ForeColor = Color.FromArgb(31, 97, 141); // Chữ xanh đậm cho nét
                statusStrip1.RenderMode = ToolStripRenderMode.Professional;
                statusStrip1.Height = 30; // Cho thanh cao lên chút cho cân đối
            }

            // 3. CHỈNH VÙNG NỀN Ở GIỮA (Giữ nguyên màu xám cực nhẹ này là đẹp nhất)
            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient)
                {
                    ctl.BackColor = Color.FromArgb(245, 246, 250);
                    break;
                }
            }

            // --- Cấu hình Tiêu đề ---
            lblLoiChao.AutoSize = false;
            lblLoiChao.Text = "CHÀO MỪNG BẠN ĐẾN VỚI HỆ THỐNG" + Environment.NewLine + "QUẢN LÝ ĐIỂM TRƯỜNG TIỂU HỌC";
            lblLoiChao.Font = new Font("Segoe UI", 26, FontStyle.Bold); // Size 26 cho đỡ "béo"
            lblLoiChao.TextAlignment = ContentAlignment.TopCenter; // Dùng TopCenter cho lành
            lblLoiChao.Padding = new Padding(0, 5, 0, 0); // Đẩy chữ xuống hẳn 30px, bao không khuất!
            lblLoiChao.ForeColor = Color.FromArgb(0, 122, 204);

            // --- CẤU HÌNH HƯỚNG DẪN ---
            lblHuongDan.AutoSize = false;
            lblHuongDan.Text = "Vui lòng chọn chức năng ở mnu để bắt đầu";
            lblHuongDan.Font = new Font("Segoe UI", 12, FontStyle.Italic);
            lblHuongDan.ForeColor = Color.Gray;
            lblHuongDan.TextAlignment = ContentAlignment.TopCenter;

            // --- CẤU HÌNH LINE ---
            lblLine.Text = "";
            lblLine.AutoSize = false;
            lblLine.Height = 2;
            lblLine.BackColor = Color.LightGray;

            CanChinhLoiChao();

            // Hiển thị thanh trạng thái
            lblTrangThai.Text = $"Đã đăng nhập | Vai trò: {Session.Role} | Xin chào: {Session.TenDangNhap}";

            // Phân quyền mnu
            PhanQuyen();
        }
        private void CanChinhLoiChao()
        {
            if (pnlMain == null || lblLoiChao == null) return;

            // 1. Tiêu đề: Siết Width còn 700 để chữ TỰ ĐỘNG xuống dòng
            lblLoiChao.Width = 750;
            lblLoiChao.Height = 180;
            lblLoiChao.Left = (pnlMain.Width - lblLoiChao.Width) / 2;
            lblLoiChao.Top = 130; // Đẩy cả cụm lên cao một chút cho đẹp

            // 2. Đường kẻ: Nằm ngay dưới dòng thứ 2 (Khoảng cách 130px từ Top label)
            lblLine.Width = 450;
            lblLine.Height = 2;
            lblLine.Left = (pnlMain.Width - lblLine.Width) / 2;
            lblLine.Top = lblLoiChao.Top + 100;

            // 3. Hướng dẫn: Cách đường kẻ 30px
            lblHuongDan.Width = pnlMain.Width;
            lblHuongDan.Height = 40;
            lblHuongDan.Left = 0;
            lblHuongDan.Top = lblLine.Top + 30;

        }

        private void panelMain_Resize(object sender, EventArgs e)
        {
            CanChinhLoiChao();
        }

        private void PhanQuyen()
        {
            // ===== RESET các mục có phân quyền =====
            mnuQuanLy.Enabled = true;
            mnuBaoCaoThongKe.Enabled = true;
            mnuCaNhan.Enabled = true;

            mnuHocSinh.Enabled = true;
            mnuLopHoc.Enabled = true;
            mnuPhanLop.Enabled = true;
            mnuBangDiem.Enabled = true;



            // ===== ADMIN =====
            if (Session.Role == "Admin")
            {
                // Admin dùng tất cả, không cần tắt gì
            }

            // ===== GIÁO VIÊN =====
            else if (Session.Role == "GiaoVien")
            {
                // Trong Quản lý: chỉ được vào Bảng điểm + Phân công giảng dạy
                mnuHocSinh.Enabled = false;
                mnuLopHoc.Enabled = false;             
                mnuPhanLop.Enabled = false;

                mnuBangDiem.Enabled = true;
           


                // Báo cáo thống kê: được vào
                mnuBaoCaoThongKe.Enabled = true;

            }

            // ===== HỌC SINH =====
            else if (Session.Role == "HocSinh")
            {
                // Không được vào quản lý, danh mục, báo cáo
                mnuQuanLy.Enabled = false;
                mnuBaoCaoThongKe.Enabled = false;

            }
        }

        private void OpenChildForm(Form childForm)
        {
            // 1. Kiểm tra form đã mở chưa
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == childForm.GetType())
                {
                    frm.Activate(); // focus lại form cũ
                    return;
                }
            }

            // 2. Ẩn màn hình chào
            if (pnlMain != null)
                pnlMain.Visible = false;


            // 3. Gán làm MDI con
            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized;

            // 4. Hiển thị
            childForm.Show();

        }

        private void mnuHocSinh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHocSinh());

        }

        private void mnuBangDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBangDiem());
        }
    }

}



