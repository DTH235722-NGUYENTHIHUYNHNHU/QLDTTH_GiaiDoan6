using QuanLyDiemTruongTieuHoc.Common;
using QuanLyDiemTruongTieuHoc.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Azure.Core.HttpHeader;

namespace QuanLyDiemTruongTieuHoc.Forms
{
    public partial class frmBangDiem : Form
    {
        public frmBangDiem()
        {
            InitializeComponent();
        }

        private void btnTaiDanhSach_Click(object sender, EventArgs e)
        {
            if (cboNamHoc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn năm học.");
                cboNamHoc.Focus();
                return;
            }

            if (cboHocKy.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn học kỳ.");
                cboHocKy.Focus();
                return;
            }

            if (cboLopHoc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn lớp học.");
                cboLopHoc.Focus();
                return;
            }

            if (cboMonHoc.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn môn học.");
                cboMonHoc.Focus();
                return;
            }

            string maNamHoc = cboNamHoc.SelectedValue.ToString();
            string maHocKy = cboHocKy.SelectedValue.ToString();
            string maLop = cboLopHoc.SelectedValue.ToString();
            string maMon = cboMonHoc.SelectedValue.ToString();

            string sql = $@"
                SELECT 
                    ROW_NUMBER() OVER (ORDER BY hs.MaHS) AS STT,
                    hs.MaHS,
                    hs.HoTen,
                    bd.DiemGiuaKy AS DiemGK,
                    bd.DiemCuoiKy AS DiemCK,
                    CASE 
                        WHEN bd.DiemGiuaKy IS NULL OR bd.DiemCuoiKy IS NULL THEN NULL
                        ELSE ROUND((bd.DiemGiuaKy + bd.DiemCuoiKy * 2.0) / 3, 1)
                    END AS DiemTB,
                    bd.MucDanhGia AS MucDanhGia,
                    bd.NhanXetRieng AS NhanXetRieng
                FROM PhanLops pl
                INNER JOIN HocSinhs hs ON pl.MaHS = hs.MaHS
                LEFT JOIN BangDiems bd 
                    ON bd.MaHS = hs.MaHS
                    AND bd.MaMon = '{maMon}'
                    AND bd.MaHocKy = {maHocKy}
                WHERE pl.MaLop = '{maLop}'
                  AND pl.MaNamHoc = {maNamHoc}
                ORDER BY hs.MaHS";

            DataTable dt = DBHelper.LoadData(sql);

            dgvBangDiem.DataSource = dt;
            CapNhatTrangThaiNhap();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có học sinh nào trong lớp này.");
            }
        }

        private bool MonCoTinhDiem(string maMon)
        {
            string sql = $@"
        SELECT CoTinhDiem
        FROM MonHocs
        WHERE MaMon = '{maMon}'";

            DataTable dt = DBHelper.LoadData(sql);

            if (dt.Rows.Count == 0)
                return true;

            return Convert.ToBoolean(dt.Rows[0]["CoTinhDiem"]);
        }

        private void CapNhatTrangThaiNhap()
        {
            if (cboMonHoc.SelectedIndex == -1 || cboMonHoc.SelectedValue == null)
                return;

            if (cboMonHoc.SelectedValue is DataRowView) return;

            string maMon = cboMonHoc.SelectedValue.ToString();
            bool coTinhDiem = MonCoTinhDiem(maMon);

            // Đổi lại đúng tên cột Name trong DataGridView của m
            dgvBangDiem.Columns["colDiemGK"].ReadOnly = !coTinhDiem;
            dgvBangDiem.Columns["colDiemCK"].ReadOnly = !coTinhDiem;
            dgvBangDiem.Columns["colDiemTB"].ReadOnly = true; // luôn khóa vì tự tính

            dgvBangDiem.Columns["colMucDanhGia"].ReadOnly = coTinhDiem;


            // Tô màu cho dễ nhìn
            dgvBangDiem.Columns["colDiemGK"].DefaultCellStyle.BackColor =
                coTinhDiem ? Color.White : Color.LightGray;

            dgvBangDiem.Columns["colDiemCK"].DefaultCellStyle.BackColor =
                coTinhDiem ? Color.White : Color.LightGray;

            dgvBangDiem.Columns["colDiemTB"].DefaultCellStyle.BackColor = Color.LightGray;

            dgvBangDiem.Columns["colMucDanhGia"].DefaultCellStyle.BackColor =
                coTinhDiem ? Color.LightGray : Color.White;


        }
        private void frmBangDiem_Load(object sender, EventArgs e)
        {
            dgvBangDiem.AutoGenerateColumns = false;


            // load dữ liệu ban đầu
            LoadNamHoc();
            LoadLop();

            // reset combobox phụ thuộc
            cboHocKy.DataSource = null;
            cboMonHoc.DataSource = null;
            cboMonHoc.SelectedIndexChanged += cboMonHoc_SelectedIndexChanged;
        }
        void LoadNamHoc()
        {
            string sql = @"
                SELECT MaNamHoc, TenNamHoc
                FROM NamHocs
                ORDER BY MaNamHoc DESC";

            DataTable dt = DBHelper.LoadData(sql);
            cboNamHoc.DataSource = dt;
            cboNamHoc.DisplayMember = "TenNamHoc";
            cboNamHoc.ValueMember = "MaNamHoc";
            cboNamHoc.SelectedIndex = -1;
        }

        void LoadHocKy()
        {
            if (cboNamHoc.SelectedIndex == -1 || cboNamHoc.SelectedValue == null)
            {
                cboHocKy.DataSource = null;
                return;
            }

            if (cboNamHoc.SelectedValue is DataRowView) return;

            string maNamHoc = cboNamHoc.SelectedValue.ToString();

            string sql = $@"
            SELECT MaHocKy, TenHocKy
            FROM HocKys
            WHERE MaNamHoc = {maNamHoc}
            ORDER BY MaHocKy";

            DataTable dt = DBHelper.LoadData(sql);
            cboHocKy.DataSource = dt;
            cboHocKy.DisplayMember = "TenHocKy";
            cboHocKy.ValueMember = "MaHocKy";
            cboHocKy.SelectedIndex = -1;
        }

        void LoadLop()
        {
            string sql = "";

            if (Session.Role == "Admin")
            {
                sql = @"
                    SELECT MaLop, TenLop
                    FROM Lops
                    ORDER BY TenLop";
            }
            else
            {
                sql = $@"
                    SELECT DISTINCT l.MaLop, l.TenLop
                    FROM PhanCongGiangDays pc
                    INNER JOIN Lops l ON pc.MaLop = l.MaLop
                    WHERE pc.MaGV = '{Session.MaND}'
                    ORDER BY l.TenLop";
            }

            DataTable dt = DBHelper.LoadData(sql);
            cboLopHoc.DataSource = dt;
            cboLopHoc.DisplayMember = "TenLop";
            cboLopHoc.ValueMember = "MaLop";
            cboLopHoc.SelectedIndex = -1;
        }

        void LoadMonHoc()
        {
            if (cboLopHoc.SelectedIndex == -1 || cboLopHoc.SelectedValue == null)
            {
                cboMonHoc.DataSource = null;
                return;
            }

            if (cboLopHoc.SelectedValue is DataRowView) return;

            string maLop = cboLopHoc.SelectedValue.ToString();
            string sql = "";

            if (Session.Role == "Admin")
            {
                sql = $@"
            SELECT DISTINCT m.MaMon, m.TenMon
            FROM MonHocs m
            INNER JOIN Lops l ON m.MaKhoi = l.MaKhoi
            WHERE l.MaLop = '{maLop}'
            ORDER BY m.TenMon";
            }
            else
            {
                sql = $@"
            SELECT DISTINCT m.MaMon, m.TenMon
            FROM PhanCongGiangDays pc
            INNER JOIN MonHocs m ON pc.MaMon = m.MaMon
            WHERE pc.MaGV = '{Session.MaND}'
              AND pc.MaLop = '{maLop}'
            ORDER BY m.TenMon";
            }


            DataTable dt = DBHelper.LoadData(sql);

            cboMonHoc.DataSource = dt;
            cboMonHoc.DisplayMember = "TenMon";
            cboMonHoc.ValueMember = "MaMon";
            cboMonHoc.SelectedIndex = -1;
        }

        private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMonHoc();
        }

        private void cboNamHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHocKy();
        }

        private void cboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatTrangThaiNhap();
        }

        private void btnThoats_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
