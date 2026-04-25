namespace QuanLyDiemTruongTieuHoc.Forms
{
    partial class frmBangDiem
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
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            grbThongTinChon = new GroupBox();
            btnTaiDanhSach = new Button();
            btnLamMoi = new Button();
            cboMonHoc = new ComboBox();
            cboHocKy = new ComboBox();
            lblHocKy = new Label();
            lblMonHoc = new Label();
            cboLopHoc = new ComboBox();
            cboNamHoc = new ComboBox();
            lblNamHoc = new Label();
            lblLopHoc = new Label();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtDiaChi = new TextBox();
            label6 = new Label();
            dgvBangDiem = new DataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMaDiem = new DataGridViewTextBoxColumn();
            colMaHS = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colMaMon = new DataGridViewTextBoxColumn();
            colMaHocKy = new DataGridViewTextBoxColumn();
            colDiemGK = new DataGridViewTextBoxColumn();
            colDiemCK = new DataGridViewTextBoxColumn();
            colDiemTB = new DataGridViewTextBoxColumn();
            colMucDanhGia = new DataGridViewTextBoxColumn();
            colNhanXetRieng = new DataGridViewTextBoxColumn();
            btnLuuDiem = new Button();
            btnXoaDiem = new Button();
            btnThoats = new Button();
            lblDanhSachBangDiem = new Label();
            grbThongTinChon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).BeginInit();
            SuspendLayout();
            // 
            // grbThongTinChon
            // 
            grbThongTinChon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grbThongTinChon.Controls.Add(btnTaiDanhSach);
            grbThongTinChon.Controls.Add(btnLamMoi);
            grbThongTinChon.Controls.Add(cboMonHoc);
            grbThongTinChon.Controls.Add(cboHocKy);
            grbThongTinChon.Controls.Add(lblHocKy);
            grbThongTinChon.Controls.Add(lblMonHoc);
            grbThongTinChon.Controls.Add(cboLopHoc);
            grbThongTinChon.Controls.Add(cboNamHoc);
            grbThongTinChon.Controls.Add(lblNamHoc);
            grbThongTinChon.Controls.Add(lblLopHoc);
            grbThongTinChon.Controls.Add(guna2HtmlLabel1);
            grbThongTinChon.Controls.Add(txtDiaChi);
            grbThongTinChon.Controls.Add(label6);
            grbThongTinChon.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            grbThongTinChon.Location = new Point(2, 1);
            grbThongTinChon.Name = "grbThongTinChon";
            grbThongTinChon.Size = new Size(909, 141);
            grbThongTinChon.TabIndex = 1;
            grbThongTinChon.TabStop = false;
            grbThongTinChon.Text = "Thông tin chọn:";
            // 
            // btnTaiDanhSach
            // 
            btnTaiDanhSach.Anchor = AnchorStyles.None;
            btnTaiDanhSach.Location = new Point(298, 100);
            btnTaiDanhSach.Name = "btnTaiDanhSach";
            btnTaiDanhSach.Size = new Size(103, 34);
            btnTaiDanhSach.TabIndex = 35;
            btnTaiDanhSach.Text = "Tải danh sách";
            btnTaiDanhSach.UseVisualStyleBackColor = true;
            btnTaiDanhSach.Click += btnTaiDanhSach_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.None;
            btnLamMoi.Location = new Point(465, 100);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(103, 34);
            btnLamMoi.TabIndex = 34;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // cboMonHoc
            // 
            cboMonHoc.Anchor = AnchorStyles.None;
            cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonHoc.FormattingEnabled = true;
            cboMonHoc.Location = new Point(540, 55);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new Size(169, 25);
            cboMonHoc.TabIndex = 32;
            cboMonHoc.SelectedIndexChanged += cboMonHoc_SelectedIndexChanged;
            // 
            // cboHocKy
            // 
            cboHocKy.Anchor = AnchorStyles.None;
            cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new Point(540, 21);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(169, 25);
            cboHocKy.TabIndex = 31;
            // 
            // lblHocKy
            // 
            lblHocKy.Anchor = AnchorStyles.None;
            lblHocKy.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHocKy.Location = new Point(475, 24);
            lblHocKy.Name = "lblHocKy";
            lblHocKy.Size = new Size(59, 17);
            lblHocKy.TabIndex = 30;
            lblHocKy.Text = "Học kỳ:";
            lblHocKy.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMonHoc
            // 
            lblMonHoc.Anchor = AnchorStyles.None;
            lblMonHoc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonHoc.Location = new Point(465, 58);
            lblMonHoc.Name = "lblMonHoc";
            lblMonHoc.Size = new Size(69, 17);
            lblMonHoc.TabIndex = 29;
            lblMonHoc.Text = "Môn học:";
            lblMonHoc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cboLopHoc
            // 
            cboLopHoc.Anchor = AnchorStyles.None;
            cboLopHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLopHoc.FormattingEnabled = true;
            cboLopHoc.Location = new Point(243, 55);
            cboLopHoc.Name = "cboLopHoc";
            cboLopHoc.Size = new Size(169, 25);
            cboLopHoc.TabIndex = 28;
            cboLopHoc.SelectedIndexChanged += cboLopHoc_SelectedIndexChanged;
            // 
            // cboNamHoc
            // 
            cboNamHoc.Anchor = AnchorStyles.None;
            cboNamHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new Point(243, 21);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new Size(169, 25);
            cboNamHoc.TabIndex = 27;
            cboNamHoc.SelectedIndexChanged += cboNamHoc_SelectedIndexChanged;
            // 
            // lblNamHoc
            // 
            lblNamHoc.Anchor = AnchorStyles.None;
            lblNamHoc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNamHoc.Location = new Point(168, 24);
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(69, 17);
            lblNamHoc.TabIndex = 26;
            lblNamHoc.Text = "Năm học:";
            lblNamHoc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLopHoc
            // 
            lblLopHoc.Anchor = AnchorStyles.None;
            lblLopHoc.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLopHoc.Location = new Point(168, 58);
            lblLopHoc.Name = "lblLopHoc";
            lblLopHoc.Size = new Size(69, 17);
            lblLopHoc.TabIndex = 25;
            lblLopHoc.Text = "Lớp học:";
            lblLopHoc.TextAlign = ContentAlignment.MiddleRight;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.Anchor = AnchorStyles.None;
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(910, 173);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(222, 19);
            guna2HtmlLabel1.TabIndex = 24;
            guna2HtmlLabel1.Text = "Lưu ý: Kiểm tra thông tin trước khi lưu.";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.None;
            txtDiaChi.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiaChi.Location = new Point(443, 172);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(453, 25);
            txtDiaChi.TabIndex = 11;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(386, 175);
            label6.Name = "label6";
            label6.Size = new Size(54, 17);
            label6.TabIndex = 9;
            label6.Text = "Địa chỉ: ";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvBangDiem
            // 
            dgvBangDiem.AllowUserToAddRows = false;
            dgvBangDiem.AllowUserToDeleteRows = false;
            dgvBangDiem.AllowUserToResizeRows = false;
            dgvBangDiem.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBangDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangDiem.BackgroundColor = SystemColors.Window;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = SystemColors.Control;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvBangDiem.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvBangDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangDiem.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaDiem, colMaHS, colHoTen, colMaMon, colMaHocKy, colDiemGK, colDiemCK, colDiemTB, colMucDanhGia, colNhanXetRieng });
            dgvBangDiem.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvBangDiem.Location = new Point(2, 183);
            dgvBangDiem.Name = "dgvBangDiem";
            dgvBangDiem.RowHeadersVisible = false;
            dgvBangDiem.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvBangDiem.Size = new Size(909, 215);
            dgvBangDiem.TabIndex = 27;
            // 
            // colSTT
            // 
            colSTT.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colSTT.DataPropertyName = "STT";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSTT.DefaultCellStyle = dataGridViewCellStyle9;
            colSTT.HeaderText = "STT";
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            colSTT.Width = 55;
            // 
            // colMaDiem
            // 
            colMaDiem.DataPropertyName = "MaDiem";
            colMaDiem.HeaderText = "Mã điểm";
            colMaDiem.Name = "colMaDiem";
            colMaDiem.ReadOnly = true;
            colMaDiem.Visible = false;
            // 
            // colMaHS
            // 
            colMaHS.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colMaHS.DataPropertyName = "MaHS";
            colMaHS.HeaderText = "Mã HS";
            colMaHS.Name = "colMaHS";
            colMaHS.ReadOnly = true;
            colMaHS.Width = 75;
            // 
            // colHoTen
            // 
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colHoTen.DataPropertyName = "HoTen";
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colHoTen.DefaultCellStyle = dataGridViewCellStyle10;
            colHoTen.HeaderText = "Họ tên";
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            colHoTen.Width = 76;
            // 
            // colMaMon
            // 
            colMaMon.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colMaMon.DataPropertyName = "MaMon";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaMon.DefaultCellStyle = dataGridViewCellStyle11;
            colMaMon.HeaderText = "Mã môn";
            colMaMon.Name = "colMaMon";
            colMaMon.ReadOnly = true;
            colMaMon.Visible = false;
            // 
            // colMaHocKy
            // 
            colMaHocKy.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colMaHocKy.DataPropertyName = "MaHocKy";
            colMaHocKy.HeaderText = "Mã học kỳ";
            colMaHocKy.Name = "colMaHocKy";
            colMaHocKy.ReadOnly = true;
            colMaHocKy.Visible = false;
            // 
            // colDiemGK
            // 
            colDiemGK.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colDiemGK.DataPropertyName = "DiemGK";
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDiemGK.DefaultCellStyle = dataGridViewCellStyle12;
            colDiemGK.HeaderText = "Điểm GK";
            colDiemGK.Name = "colDiemGK";
            colDiemGK.Width = 88;
            // 
            // colDiemCK
            // 
            colDiemCK.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            colDiemCK.DataPropertyName = "DiemCK";
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDiemCK.DefaultCellStyle = dataGridViewCellStyle13;
            colDiemCK.HeaderText = "Điểm CK";
            colDiemCK.Name = "colDiemCK";
            colDiemCK.Width = 87;
            // 
            // colDiemTB
            // 
            colDiemTB.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDiemTB.DataPropertyName = "DiemTB";
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDiemTB.DefaultCellStyle = dataGridViewCellStyle14;
            colDiemTB.HeaderText = "Điểm TB";
            colDiemTB.Name = "colDiemTB";
            colDiemTB.ReadOnly = true;
            // 
            // colMucDanhGia
            // 
            colMucDanhGia.DataPropertyName = "MucDanhGia";
            colMucDanhGia.HeaderText = "Mức đánh giá";
            colMucDanhGia.Name = "colMucDanhGia";
            // 
            // colNhanXetRieng
            // 
            colNhanXetRieng.DataPropertyName = "NhanXetRieng";
            colNhanXetRieng.HeaderText = "Nhận xét riêng";
            colNhanXetRieng.Name = "colNhanXetRieng";
            // 
            // btnLuuDiem
            // 
            btnLuuDiem.Anchor = AnchorStyles.Bottom;
            btnLuuDiem.Font = new Font("Segoe UI", 10F);
            btnLuuDiem.Location = new Point(232, 404);
            btnLuuDiem.Name = "btnLuuDiem";
            btnLuuDiem.Size = new Size(103, 34);
            btnLuuDiem.TabIndex = 34;
            btnLuuDiem.Text = "Lưu điểm";
            btnLuuDiem.UseVisualStyleBackColor = true;
            // 
            // btnXoaDiem
            // 
            btnXoaDiem.Anchor = AnchorStyles.Bottom;
            btnXoaDiem.Font = new Font("Segoe UI", 10F);
            btnXoaDiem.Location = new Point(388, 404);
            btnXoaDiem.Name = "btnXoaDiem";
            btnXoaDiem.Size = new Size(103, 34);
            btnXoaDiem.TabIndex = 35;
            btnXoaDiem.Text = "Xóa điểm";
            btnXoaDiem.UseVisualStyleBackColor = true;
            // 
            // btnThoats
            // 
            btnThoats.Anchor = AnchorStyles.Bottom;
            btnThoats.Font = new Font("Segoe UI", 10F);
            btnThoats.Location = new Point(542, 404);
            btnThoats.Name = "btnThoats";
            btnThoats.Size = new Size(103, 34);
            btnThoats.TabIndex = 37;
            btnThoats.Text = "Thoát";
            btnThoats.UseVisualStyleBackColor = true;
            btnThoats.Click += btnThoats_Click;
            // 
            // lblDanhSachBangDiem
            // 
            lblDanhSachBangDiem.AutoSize = true;
            lblDanhSachBangDiem.Font = new Font("Segoe UI", 10F);
            lblDanhSachBangDiem.Location = new Point(12, 155);
            lblDanhSachBangDiem.Name = "lblDanhSachBangDiem";
            lblDanhSachBangDiem.Size = new Size(142, 19);
            lblDanhSachBangDiem.TabIndex = 38;
            lblDanhSachBangDiem.Text = "Danh sách bảng điểm";
            // 
            // frmBangDiem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 450);
            Controls.Add(lblDanhSachBangDiem);
            Controls.Add(btnThoats);
            Controls.Add(btnXoaDiem);
            Controls.Add(btnLuuDiem);
            Controls.Add(dgvBangDiem);
            Controls.Add(grbThongTinChon);
            Name = "frmBangDiem";
            Text = "Quản lý bảng điểm";
            Load += frmBangDiem_Load;
            grbThongTinChon.ResumeLayout(false);
            grbThongTinChon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grbThongTinChon;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private TextBox txtDiaChi;
        private Label label6;
        private ComboBox cboMonHoc;
        private ComboBox cboHocKy;
        private Label lblHocKy;
        private Label lblMonHoc;
        private ComboBox cboLopHoc;
        private ComboBox cboNamHoc;
        private Label lblNamHoc;
        private Label lblLopHoc;
        private Button btnLamMoi;
        private DataGridView dgvBangDiem;
        private Button btnLuuDiem;
        private Button btnXoaDiem;
        private Button btnThoats;
        private Label lblDanhSachBangDiem;
        private Button btnTaiDanhSach;
        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colMaDiem;
        private DataGridViewTextBoxColumn colMaHS;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colMaMon;
        private DataGridViewTextBoxColumn colMaHocKy;
        private DataGridViewTextBoxColumn colDiemGK;
        private DataGridViewTextBoxColumn colDiemCK;
        private DataGridViewTextBoxColumn colDiemTB;
        private DataGridViewTextBoxColumn colMucDanhGia;
        private DataGridViewTextBoxColumn colNhanXetRieng;
    }
}