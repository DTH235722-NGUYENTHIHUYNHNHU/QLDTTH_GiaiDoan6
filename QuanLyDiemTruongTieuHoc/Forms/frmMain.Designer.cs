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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuHocSinh = new ToolStripMenuItem();
            mnuBangDiem = new ToolStripMenuItem();
            mnuPhanLop = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuKetQuaHocTapTheoLop = new ToolStripMenuItem();
            mnuCaNhan = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            lblChao = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblMoTa = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlMain = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblLine = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblHuongDan = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblLoiChao = new Guna.UI2.WinForms.Guna2HtmlLabel();
            mnuPhieuLienLac = new ToolStripMenuItem();
            mnuLopHoc = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            pnlMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.AutoSize = false;
            menuStrip1.BackColor = SystemColors.Control;
            menuStrip1.Font = new Font("Segoe UI", 11F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuCaNhan });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(11, 11, 0, 11);
            menuStrip1.Size = new Size(914, 46);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.BackColor = Color.Transparent;
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.ForeColor = Color.Black;
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(83, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(180, 24);
            mnuDangXuat.Text = "Đăng xuất";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(180, 24);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(180, 24);
            mnuThoat.Text = "Thoát";
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuLopHoc, mnuHocSinh, mnuBangDiem, mnuPhanLop });
            mnuQuanLy.ForeColor = Color.Black;
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(71, 24);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuHocSinh
            // 
            mnuHocSinh.Name = "mnuHocSinh";
            mnuHocSinh.Size = new Size(180, 24);
            mnuHocSinh.Text = "Học sinh";
            mnuHocSinh.Click += mnuHocSinh_Click;
            // 
            // mnuBangDiem
            // 
            mnuBangDiem.Name = "mnuBangDiem";
            mnuBangDiem.Size = new Size(180, 24);
            mnuBangDiem.Text = "Bảng điểm";
            mnuBangDiem.Click += mnuBangDiem_Click;
            // 
            // mnuPhanLop
            // 
            mnuPhanLop.Name = "mnuPhanLop";
            mnuPhanLop.Size = new Size(180, 24);
            mnuPhanLop.Text = "Phân lớp ";
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuKetQuaHocTapTheoLop });
            mnuBaoCaoThongKe.ForeColor = Color.Black;
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(141, 24);
            mnuBaoCaoThongKe.Text = "Báo cáo thống kê ";
            // 
            // mnuKetQuaHocTapTheoLop
            // 
            mnuKetQuaHocTapTheoLop.Name = "mnuKetQuaHocTapTheoLop";
            mnuKetQuaHocTapTheoLop.Size = new Size(243, 24);
            mnuKetQuaHocTapTheoLop.Text = "Kết quả học tập theo lớp";
            // 
            // mnuCaNhan
            // 
            mnuCaNhan.DropDownItems.AddRange(new ToolStripItem[] { mnuPhieuLienLac });
            mnuCaNhan.ForeColor = Color.Black;
            mnuCaNhan.Name = "mnuCaNhan";
            mnuCaNhan.Size = new Size(74, 24);
            mnuCaNhan.Text = "Cá nhân";
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = SystemColors.Control;
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel2, lblLienKet });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(914, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.BackColor = Color.White;
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(95, 17);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.BackColor = Color.White;
            toolStripStatusLabel2.ForeColor = Color.Black;
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(757, 17);
            toolStripStatusLabel2.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.BackColor = Color.White;
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(45, 17);
            lblLienKet.Text = "© 2026";
            // 
            // lblChao
            // 
            lblChao.AutoSize = false;
            lblChao.BackColor = Color.Transparent;
            lblChao.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChao.Location = new Point(12, 35);
            lblChao.Name = "lblChao";
            lblChao.Size = new Size(955, 39);
            lblChao.TabIndex = 0;
            lblChao.Text = null;
            lblChao.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblMoTa
            // 
            lblMoTa.BackColor = Color.Transparent;
            lblMoTa.Location = new Point(296, 266);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(3, 2);
            lblMoTa.TabIndex = 1;
            lblMoTa.Text = null;
            lblMoTa.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = SystemColors.Control;
            pnlMain.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMain.Controls.Add(lblLine);
            pnlMain.Controls.Add(lblHuongDan);
            pnlMain.Controls.Add(lblLoiChao);
            pnlMain.CustomizableEdges = customizableEdges1;
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 46);
            pnlMain.Name = "pnlMain";
            pnlMain.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlMain.Size = new Size(914, 532);
            pnlMain.TabIndex = 3;
            // 
            // lblLine
            // 
            lblLine.BackColor = Color.Transparent;
            lblLine.Location = new Point(12, 54);
            lblLine.Name = "lblLine";
            lblLine.Size = new Size(3, 2);
            lblLine.TabIndex = 5;
            lblLine.Text = null;
            // 
            // lblHuongDan
            // 
            lblHuongDan.BackColor = Color.Transparent;
            lblHuongDan.Font = new Font("Segoe UI", 11F);
            lblHuongDan.Location = new Point(15, 27);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(3, 2);
            lblHuongDan.TabIndex = 1;
            lblHuongDan.Text = null;
            lblHuongDan.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblLoiChao
            // 
            lblLoiChao.BackColor = Color.Transparent;
            lblLoiChao.Font = new Font("Segoe UI", 20F);
            lblLoiChao.Location = new Point(14, 7);
            lblLoiChao.Name = "lblLoiChao";
            lblLoiChao.Size = new Size(3, 2);
            lblLoiChao.TabIndex = 0;
            lblLoiChao.Text = null;
            lblLoiChao.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // mnuPhieuLienLac
            // 
            mnuPhieuLienLac.Name = "mnuPhieuLienLac";
            mnuPhieuLienLac.Size = new Size(180, 24);
            mnuPhieuLienLac.Text = "Phiếu liên lạc";
            // 
            // mnuLopHoc
            // 
            mnuLopHoc.Name = "mnuLopHoc";
            mnuLopHoc.Size = new Size(180, 24);
            mnuLopHoc.Text = "Lớp học";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(914, 600);
            Controls.Add(pnlMain);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 11F);
            ForeColor = Color.FromArgb(47, 54, 64);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý điểm trường tiểu học";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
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
        private ToolStripMenuItem mnuHocSinh;
        private ToolStripMenuItem mnuBangDiem;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private ToolStripMenuItem mnuKetQuaHocTapTheoLop;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblLienKet;
        private ToolStripMenuItem mnuPhanLop;
        private ToolStripMenuItem mnuCaNhan;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblChao;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblMoTa;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlMain;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblHuongDan;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLoiChao;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLine;
        private ToolStripMenuItem mnuPhieuLienLac;
        private ToolStripMenuItem mnuLopHoc;
    }
}