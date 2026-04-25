namespace QuanLyDiemTruongTieuHoc.Forms
{
    partial class frmHocSinh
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            grbThongTinHocSinh = new GroupBox();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            btnLuu = new Button();
            btnSua = new Button();
            btnHuy = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            btnThem = new Button();
            txtTenPH = new TextBox();
            label5 = new Label();
            txtDiaChi = new TextBox();
            label6 = new Label();
            txtSDTPH = new TextBox();
            label4 = new Label();
            cboTrangThai = new ComboBox();
            cboGioiTinh = new ComboBox();
            label7 = new Label();
            label3 = new Label();
            dtpNgaySinh = new DateTimePicker();
            label2 = new Label();
            txtHoTen = new TextBox();
            txtMaHS = new TextBox();
            label1 = new Label();
            label = new Label();
            dgvHocSinh = new DataGridView();
            MaHS = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            TenPhuHuynh = new DataGridViewTextBoxColumn();
            SDTPhuHuynh = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            lblDanhSachHocSinh = new Label();
            grbThongTinHocSinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHocSinh).BeginInit();
            SuspendLayout();
            // 
            // grbThongTinHocSinh
            // 
            grbThongTinHocSinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grbThongTinHocSinh.Controls.Add(guna2HtmlLabel1);
            grbThongTinHocSinh.Controls.Add(btnTimKiem);
            grbThongTinHocSinh.Controls.Add(txtTimKiem);
            grbThongTinHocSinh.Controls.Add(btnLuu);
            grbThongTinHocSinh.Controls.Add(btnSua);
            grbThongTinHocSinh.Controls.Add(btnHuy);
            grbThongTinHocSinh.Controls.Add(btnXoa);
            grbThongTinHocSinh.Controls.Add(btnThoat);
            grbThongTinHocSinh.Controls.Add(btnThem);
            grbThongTinHocSinh.Controls.Add(txtTenPH);
            grbThongTinHocSinh.Controls.Add(label5);
            grbThongTinHocSinh.Controls.Add(txtDiaChi);
            grbThongTinHocSinh.Controls.Add(label6);
            grbThongTinHocSinh.Controls.Add(txtSDTPH);
            grbThongTinHocSinh.Controls.Add(label4);
            grbThongTinHocSinh.Controls.Add(cboTrangThai);
            grbThongTinHocSinh.Controls.Add(cboGioiTinh);
            grbThongTinHocSinh.Controls.Add(label7);
            grbThongTinHocSinh.Controls.Add(label3);
            grbThongTinHocSinh.Controls.Add(dtpNgaySinh);
            grbThongTinHocSinh.Controls.Add(label2);
            grbThongTinHocSinh.Controls.Add(txtHoTen);
            grbThongTinHocSinh.Controls.Add(txtMaHS);
            grbThongTinHocSinh.Controls.Add(label1);
            grbThongTinHocSinh.Controls.Add(label);
            grbThongTinHocSinh.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grbThongTinHocSinh.Location = new Point(0, 1);
            grbThongTinHocSinh.Name = "grbThongTinHocSinh";
            grbThongTinHocSinh.Size = new Size(847, 190);
            grbThongTinHocSinh.TabIndex = 0;
            grbThongTinHocSinh.TabStop = false;
            grbThongTinHocSinh.Text = "Thông tin học sinh";
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.Anchor = AnchorStyles.None;
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(549, 153);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(222, 19);
            guna2HtmlLabel1.TabIndex = 24;
            guna2HtmlLabel1.Text = "Lưu ý: Kiểm tra thông tin trước khi lưu.";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Anchor = AnchorStyles.None;
            btnTimKiem.Location = new Point(747, 106);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(84, 33);
            btnTimKiem.TabIndex = 23;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.None;
            txtTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtTimKiem.Location = new Point(549, 113);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã HS hoặc họ tên";
            txtTimKiem.Size = new Size(183, 23);
            txtTimKiem.TabIndex = 22;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.None;
            btnLuu.Location = new Point(549, 67);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(84, 33);
            btnLuu.TabIndex = 21;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.None;
            btnSua.Location = new Point(648, 28);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(84, 33);
            btnSua.TabIndex = 20;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.None;
            btnHuy.Location = new Point(648, 67);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(84, 33);
            btnHuy.TabIndex = 19;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.None;
            btnXoa.Location = new Point(747, 28);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(84, 33);
            btnXoa.TabIndex = 18;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.None;
            btnThoat.Location = new Point(747, 67);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(84, 33);
            btnThoat.TabIndex = 17;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.None;
            btnThem.Location = new Point(549, 28);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(84, 33);
            btnThem.TabIndex = 16;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTenPH
            // 
            txtTenPH.Anchor = AnchorStyles.None;
            txtTenPH.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenPH.Location = new Point(82, 124);
            txtTenPH.Name = "txtTenPH";
            txtTenPH.Size = new Size(453, 25);
            txtTenPH.TabIndex = 13;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(25, 127);
            label5.Name = "label5";
            label5.Size = new Size(51, 17);
            label5.TabIndex = 8;
            label5.Text = "Tên PH:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.None;
            txtDiaChi.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(82, 152);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(453, 25);
            txtDiaChi.TabIndex = 11;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(25, 155);
            label6.Name = "label6";
            label6.Size = new Size(54, 17);
            label6.TabIndex = 9;
            label6.Text = "Địa chỉ: ";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtSDTPH
            // 
            txtSDTPH.Anchor = AnchorStyles.None;
            txtSDTPH.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSDTPH.Location = new Point(348, 93);
            txtSDTPH.Name = "txtSDTPH";
            txtSDTPH.Size = new Size(187, 25);
            txtSDTPH.TabIndex = 14;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(273, 96);
            label4.Name = "label4";
            label4.Size = new Size(69, 17);
            label4.TabIndex = 7;
            label4.Text = "SĐT PH:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboTrangThai
            // 
            cboTrangThai.Anchor = AnchorStyles.None;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Đang học", "Đã chuyển trường ", "Đã thôi học ", "Đã hoàn thành chương trình" });
            cboTrangThai.Location = new Point(82, 93);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(169, 25);
            cboTrangThai.TabIndex = 15;
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.Anchor = AnchorStyles.None;
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.Location = new Point(82, 59);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(169, 25);
            cboGioiTinh.TabIndex = 12;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(17, 62);
            label7.Name = "label7";
            label7.Size = new Size(59, 17);
            label7.TabIndex = 10;
            label7.Text = "Giới tính:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(7, 96);
            label3.Name = "label3";
            label3.Size = new Size(69, 17);
            label3.TabIndex = 6;
            label3.Text = "Trạng thái:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Anchor = AnchorStyles.None;
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(348, 59);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(187, 25);
            dtpNgaySinh.TabIndex = 5;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(273, 62);
            label2.Name = "label2";
            label2.Size = new Size(69, 17);
            label2.TabIndex = 4;
            label2.Text = "Ngày sinh:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtHoTen
            // 
            txtHoTen.Anchor = AnchorStyles.None;
            txtHoTen.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoTen.Location = new Point(348, 28);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(187, 25);
            txtHoTen.TabIndex = 3;
            // 
            // txtMaHS
            // 
            txtMaHS.Anchor = AnchorStyles.None;
            txtMaHS.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMaHS.Location = new Point(82, 28);
            txtMaHS.Name = "txtMaHS";
            txtMaHS.Size = new Size(169, 25);
            txtMaHS.TabIndex = 2;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(273, 31);
            label1.Name = "label1";
            label1.Size = new Size(69, 17);
            label1.TabIndex = 1;
            label1.Text = "Họ và tên: ";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label
            // 
            label.Anchor = AnchorStyles.None;
            label.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label.Location = new Point(26, 31);
            label.Name = "label";
            label.Size = new Size(50, 17);
            label.TabIndex = 0;
            label.Text = "Mã HS:";
            label.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvHocSinh
            // 
            dgvHocSinh.AllowUserToResizeRows = false;
            dgvHocSinh.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHocSinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocSinh.BackgroundColor = SystemColors.Window;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHocSinh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHocSinh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHocSinh.Columns.AddRange(new DataGridViewColumn[] { MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, TenPhuHuynh, SDTPhuHuynh, colTrangThai });
            dgvHocSinh.Location = new Point(0, 216);
            dgvHocSinh.Name = "dgvHocSinh";
            dgvHocSinh.Size = new Size(848, 315);
            dgvHocSinh.TabIndex = 1;
            dgvHocSinh.CellClick += dgvHocSinh_CellClick;
            // 
            // MaHS
            // 
            MaHS.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            MaHS.DataPropertyName = "MaHS";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            MaHS.DefaultCellStyle = dataGridViewCellStyle2;
            MaHS.HeaderText = "Mã học sinh";
            MaHS.Name = "MaHS";
            MaHS.Width = 109;
            // 
            // HoTen
            // 
            HoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và tên";
            HoTen.Name = "HoTen";
            HoTen.Width = 94;
            // 
            // NgaySinh
            // 
            NgaySinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            NgaySinh.DataPropertyName = "NgaySinh";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            NgaySinh.DefaultCellStyle = dataGridViewCellStyle3;
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.Name = "NgaySinh";
            NgaySinh.Width = 95;
            // 
            // GioiTinh
            // 
            GioiTinh.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            GioiTinh.DataPropertyName = "GioiTinh";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            GioiTinh.DefaultCellStyle = dataGridViewCellStyle4;
            GioiTinh.HeaderText = "Giới tính";
            GioiTinh.Name = "GioiTinh";
            GioiTinh.Width = 58;
            // 
            // DiaChi
            // 
            DiaChi.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.Name = "DiaChi";
            DiaChi.Width = 54;
            // 
            // TenPhuHuynh
            // 
            TenPhuHuynh.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            TenPhuHuynh.DataPropertyName = "TenPhuHuynh";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TenPhuHuynh.DefaultCellStyle = dataGridViewCellStyle5;
            TenPhuHuynh.HeaderText = "Tên phụ huynh";
            TenPhuHuynh.Name = "TenPhuHuynh";
            TenPhuHuynh.Width = 115;
            // 
            // SDTPhuHuynh
            // 
            SDTPhuHuynh.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            SDTPhuHuynh.DataPropertyName = "SDTPhuHuynh";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            SDTPhuHuynh.DefaultCellStyle = dataGridViewCellStyle6;
            SDTPhuHuynh.HeaderText = "SDT Phụ huynh";
            SDTPhuHuynh.Name = "SDTPhuHuynh";
            SDTPhuHuynh.Width = 117;
            // 
            // colTrangThai
            // 
            colTrangThai.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThai.DefaultCellStyle = dataGridViewCellStyle7;
            colTrangThai.HeaderText = "Trạng Thái";
            colTrangThai.Name = "colTrangThai";
            // 
            // lblDanhSachHocSinh
            // 
            lblDanhSachHocSinh.AutoSize = true;
            lblDanhSachHocSinh.Location = new Point(8, 194);
            lblDanhSachHocSinh.Name = "lblDanhSachHocSinh";
            lblDanhSachHocSinh.Size = new Size(128, 19);
            lblDanhSachHocSinh.TabIndex = 3;
            lblDanhSachHocSinh.Text = "Danh sách học sinh";
            // 
            // frmHocSinh
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 531);
            Controls.Add(lblDanhSachHocSinh);
            Controls.Add(dgvHocSinh);
            Controls.Add(grbThongTinHocSinh);
            Font = new Font("Segoe UI", 10F);
            Name = "frmHocSinh";
            StartPosition = FormStartPosition.Manual;
            Text = "Quản lý học sinh";
            WindowState = FormWindowState.Maximized;
            Load += frmHocSinh_Load;
            grbThongTinHocSinh.ResumeLayout(false);
            grbThongTinHocSinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHocSinh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grbThongTinHocSinh;
        private DateTimePicker dtpNgaySinh;
        private Label label2;
        private TextBox txtHoTen;
        private TextBox txtMaHS;
        private Label label1;
        private Label label;
        private TextBox txtTenPH;
        private ComboBox cboGioiTinh;
        private TextBox txtDiaChi;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private ComboBox cboTrangThai;
        private TextBox txtSDTPH;
        private Button btnThem;
        private Button btnLuu;
        private Button btnSua;
        private Button btnHuy;
        private Button btnXoa;
        private Button btnThoat;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvHocSinh;
        private Label lblDanhSachHocSinh;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private DataGridViewTextBoxColumn MaHS;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn GioiTinh;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn TenPhuHuynh;
        private DataGridViewTextBoxColumn SDTPhuHuynh;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}