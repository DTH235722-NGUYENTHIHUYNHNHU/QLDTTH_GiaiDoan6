namespace QuanLyDiemTruongTieuHoc.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuGiaoVien = new ToolStripMenuItem();
            mnuLopHoc = new ToolStripMenuItem();
            mnuHocSinh = new ToolStripMenuItem();
            mnuMonHoc = new ToolStripMenuItem();
            mnuBangDiem = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuDanhSachHocSinhTheoLo = new ToolStripMenuItem();
            mnuKetQuaHocTapTheoLop = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            mnuThongTinPhanMem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            mnuPhanLop = new ToolStripMenuItem();
            mnuPhanCongGiangDay = new ToolStripMenuItem();
            mnuPhieuLienLac = new ToolStripMenuItem();
            mnuCaNhan = new ToolStripMenuItem();
            mnuThongTinCaNhan = new ToolStripMenuItem();
            xemĐiểmToolStripMenuItem = new ToolStripMenuItem();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuCaNhan, mnuTroGiup });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(69, 20);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(180, 22);
            mnuDangXuat.Text = "Đăng xuất";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(180, 22);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(180, 22);
            mnuThoat.Text = "Thoát";
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuGiaoVien, mnuLopHoc, mnuHocSinh, mnuMonHoc, mnuBangDiem, mnuPhanLop, mnuPhanCongGiangDay });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(60, 20);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuGiaoVien
            // 
            mnuGiaoVien.Name = "mnuGiaoVien";
            mnuGiaoVien.Size = new Size(186, 22);
            mnuGiaoVien.Text = "Giáo viên";
            // 
            // mnuLopHoc
            // 
            mnuLopHoc.Name = "mnuLopHoc";
            mnuLopHoc.Size = new Size(186, 22);
            mnuLopHoc.Text = "Lớp học";
            // 
            // mnuHocSinh
            // 
            mnuHocSinh.Name = "mnuHocSinh";
            mnuHocSinh.Size = new Size(186, 22);
            mnuHocSinh.Text = "Học sinh";
            // 
            // mnuMonHoc
            // 
            mnuMonHoc.Name = "mnuMonHoc";
            mnuMonHoc.Size = new Size(186, 22);
            mnuMonHoc.Text = "Môn học";
            // 
            // mnuBangDiem
            // 
            mnuBangDiem.Name = "mnuBangDiem";
            mnuBangDiem.Size = new Size(186, 22);
            mnuBangDiem.Text = "Bảng điểm";
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuDanhSachHocSinhTheoLo, mnuKetQuaHocTapTheoLop, mnuPhieuLienLac });
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(114, 20);
            mnuBaoCaoThongKe.Text = "Báo cáo thống kê ";
            // 
            // mnuDanhSachHocSinhTheoLo
            // 
            mnuDanhSachHocSinhTheoLo.Name = "mnuDanhSachHocSinhTheoLo";
            mnuDanhSachHocSinhTheoLo.Size = new Size(224, 22);
            mnuDanhSachHocSinhTheoLo.Text = "Danh sách học sinh theo lớp";
            // 
            // mnuKetQuaHocTapTheoLop
            // 
            mnuKetQuaHocTapTheoLop.Name = "mnuKetQuaHocTapTheoLop";
            mnuKetQuaHocTapTheoLop.Size = new Size(224, 22);
            mnuKetQuaHocTapTheoLop.Text = "Kết quả học tập theo lớp";
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinPhanMem });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(62, 20);
            mnuTroGiup.Text = "Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(226, 22);
            mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng";
            // 
            // mnuThongTinPhanMem
            // 
            mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
            mnuThongTinPhanMem.Size = new Size(226, 22);
            mnuThongTinPhanMem.Text = "Thông tin phần mềm ";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel2, lblLienKet });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(95, 17);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(45, 17);
            lblLienKet.Text = "© 2026";
            // 
            // mnuPhanLop
            // 
            mnuPhanLop.Name = "mnuPhanLop";
            mnuPhanLop.Size = new Size(186, 22);
            mnuPhanLop.Text = "Phân lớp ";
            // 
            // mnuPhanCongGiangDay
            // 
            mnuPhanCongGiangDay.Name = "mnuPhanCongGiangDay";
            mnuPhanCongGiangDay.Size = new Size(186, 22);
            mnuPhanCongGiangDay.Text = "Phân công giảng dạy";
            // 
            // mnuPhieuLienLac
            // 
            mnuPhieuLienLac.Name = "mnuPhieuLienLac";
            mnuPhieuLienLac.Size = new Size(224, 22);
            mnuPhieuLienLac.Text = "Phiếu liên lạc ";
            // 
            // mnuCaNhan
            // 
            mnuCaNhan.DropDownItems.AddRange(new ToolStripItem[] { mnuThongTinCaNhan, xemĐiểmToolStripMenuItem });
            mnuCaNhan.Name = "mnuCaNhan";
            mnuCaNhan.Size = new Size(63, 20);
            mnuCaNhan.Text = "Cá nhân";
            // 
            // mnuThongTinCaNhan
            // 
            mnuThongTinCaNhan.Name = "mnuThongTinCaNhan";
            mnuThongTinCaNhan.Size = new Size(180, 22);
            mnuThongTinCaNhan.Text = "Thông tin cá nhân";
            // 
            // xemĐiểmToolStripMenuItem
            // 
            xemĐiểmToolStripMenuItem.Name = "xemĐiểmToolStripMenuItem";
            xemĐiểmToolStripMenuItem.Size = new Size(180, 22);
            xemĐiểmToolStripMenuItem.Text = "Xem điểm";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(645, 17);
            toolStripStatusLabel2.Spring = true;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý điểm trường tiểu học";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuGiaoVien;
        private ToolStripMenuItem mnuLopHoc;
        private ToolStripMenuItem mnuHocSinh;
        private ToolStripMenuItem mnuMonHoc;
        private ToolStripMenuItem mnuBangDiem;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private ToolStripMenuItem mnuTroGiup;
        private ToolStripMenuItem mnuDanhSachHocSinhTheoLo;
        private ToolStripMenuItem mnuKetQuaHocTapTheoLop;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripMenuItem mnuThongTinPhanMem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblLienKet;
        private ToolStripMenuItem mnuPhanLop;
        private ToolStripMenuItem mnuPhanCongGiangDay;
        private ToolStripMenuItem mnuPhieuLienLac;
        private ToolStripMenuItem mnuCaNhan;
        private ToolStripMenuItem mnuThongTinCaNhan;
        private ToolStripMenuItem xemĐiểmToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel2;
    }
}