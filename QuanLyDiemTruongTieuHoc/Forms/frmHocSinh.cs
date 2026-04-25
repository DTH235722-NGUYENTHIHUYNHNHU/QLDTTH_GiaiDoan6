using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyDiemTruongTieuHoc.Common;

namespace QuanLyDiemTruongTieuHoc.Forms
{
    public partial class frmHocSinh : Form
    {
        public frmHocSinh()
        {
            InitializeComponent();

        }

        private void frmHocSinh_Load(object sender, EventArgs e)
        {
            LoadDanhSachHocSinh(); // load dữ liệu từ DB
            SetTrangThai(TrangThaiForm.BinhThuong);
            cboTrangThai.SelectedIndex = 0; //chọn đang học
            this.BackColor = Color.LightYellow;
        }
        // Trạng thái của form: bình thường / thêm / sửa
        enum TrangThaiForm
        {
            BinhThuong,
            Them,
            Sua
        }
        // Biến lưu trạng thái hiện tại của form
        TrangThaiForm trangThai = TrangThaiForm.BinhThuong;
        void SetTrangThai(TrangThaiForm state)
        {
            // Kiểm tra có đang nhập liệu không (Thêm hoặc Sửa)
            bool isEdit = (state != TrangThaiForm.BinhThuong);

            // ===== TEXTBOX =====
            // Chỉ cho nhập khi đang thêm hoặc sửa
            txtMaHS.Enabled = isEdit;
            txtHoTen.Enabled = isEdit;
            txtTenPH.Enabled = isEdit;
            txtDiaChi.Enabled = isEdit;
            txtSDTPH.Enabled = isEdit;
            cboGioiTinh.Enabled = isEdit;
            cboTrangThai.Enabled = isEdit;
            dtpNgaySinh.Enabled = isEdit;

            // ===== BUTTON =====
            // Khi đang nhập liệu thì khóa Thêm/Sửa/Xóa
            btnThem.Enabled = !isEdit;
            btnSua.Enabled = !isEdit;
            btnXoa.Enabled = !isEdit;

            // Khi đang nhập liệu thì mở Lưu/Hủy
            btnLuu.Enabled = isEdit;
            btnHuy.Enabled = isEdit;

            // ===== GRID =====
            // Đang sửa thì không cho click lung tung
            dgvHocSinh.Enabled = !isEdit;
        }
        private void LoadDanhSachHocSinh()
        {
            string sql = "Select MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, TenPhuHuynh, SDTPhuHuynh, TrangThai from HocSinhs";

            dgvHocSinh.DataSource = DBHelper.LoadData(sql);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Chuyển sang trạng thái thêm
            trangThai = TrangThaiForm.Them;
            SetTrangThai(trangThai);

            // Xóa trắng dữ liệu cũ để nhập mới
            XoaTrang();

            // Đưa con trỏ vào ô Mã HS
            txtMaHS.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHocSinh.CurrentRow == null || dgvHocSinh.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn học sinh để sửa.", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }

            trangThai = TrangThaiForm.Sua;
            SetTrangThai(trangThai);

            txtMaHS.Enabled = false; // không cho sửa mã
            txtHoTen.Focus();
        }

        private void dgvHocSinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHocSinh.Rows[e.RowIndex];

            txtMaHS.Text = row.Cells["MaHS"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
            txtTenPH.Text = row.Cells["TenPhuHuynh"].Value?.ToString() ?? "";
            txtSDTPH.Text = row.Cells["SDTPhuHuynh"].Value?.ToString() ?? "";
            cboTrangThai.Text = row.Cells["colTrangThai"].Value?.ToString() ?? "";

            if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
            {
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            }

            if (row.Cells["GioiTinh"].Value != null && row.Cells["GioiTinh"].Value != DBNull.Value)
            {
                int gt = Convert.ToInt32(row.Cells["GioiTinh"].Value);

                if (gt == 1)
                    cboGioiTinh.SelectedIndex = 0; // Nam
                else
                    cboGioiTinh.SelectedIndex = 1; // Nữ
            }
        }


        private bool KiemTraDuLieu()
        {
            string maHS = txtMaHS.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            DateTime ngaySinh = dtpNgaySinh.Value.Date;

            if (string.IsNullOrWhiteSpace(maHS))
            {
                MessageBox.Show("Mã học sinh không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHS.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ tên không được để trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (cboGioiTinh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGioiTinh.Focus();
                return false;
            }

            if (cboTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn trạng thái.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangThai.Focus();
                return false;
            }

            if (ngaySinh > DateTime.Today)
            {
                MessageBox.Show("Ngày sinh không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }

            int tuoi = DateTime.Today.Year - ngaySinh.Year;
            if (ngaySinh > DateTime.Today.AddYears(-tuoi))
                tuoi--;

            if (tuoi < 6 || tuoi > 14)
            {
                MessageBox.Show("Tuổi học sinh tiểu học phải từ 6 đến 14.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }

            if (trangThai == TrangThaiForm.Them)
            {
                string sqlCheck = $"SELECT COUNT(*) FROM HocSinhs WHERE MaHS = N'{maHS.Replace("'", "''")}'";
                object result = DBHelper.ExecuteScalar(sqlCheck);

                int soLuong = Convert.ToInt32(result);
                if (soLuong > 0)
                {
                    MessageBox.Show("Mã học sinh đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaHS.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            string maHS = txtMaHS.Text.Trim().Replace("'", "''");
            string hoTen = txtHoTen.Text.Trim().Replace("'", "''");
            string diaChi = txtDiaChi.Text.Trim().Replace("'", "''");
            string tenPH = txtTenPH.Text.Trim().Replace("'", "''");
            string sdtPH = txtSDTPH.Text.Trim().Replace("'", "''");
            string trangThaiHS = cboTrangThai.Text.Trim().Replace("'", "''");
            string ngaySinh = dtpNgaySinh.Value.ToString("yyyy-MM-dd");

            int gioiTinh = (cboGioiTinh.SelectedIndex == 0) ? 1 : 0;

            string sql = "";

            if (trangThai == TrangThaiForm.Them)
            {
                sql = $@"
            INSERT INTO HocSinhs
            (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, TenPhuHuynh, SDTPhuHuynh, TrangThai)
            VALUES
            (N'{maHS}', N'{hoTen}', '{ngaySinh}', {gioiTinh}, N'{diaChi}', N'{tenPH}', N'{sdtPH}', N'{trangThaiHS}')";
            }
            else if (trangThai == TrangThaiForm.Sua)
            {
                sql = $@"
            UPDATE HocSinhs
            SET HoTen = N'{hoTen}',
                NgaySinh = '{ngaySinh}',
                GioiTinh = {gioiTinh},
                DiaChi = N'{diaChi}',
                TenPhuHuynh = N'{tenPH}',
                SDTPhuHuynh = N'{sdtPH}',
                TrangThai = N'{trangThaiHS}'
            WHERE MaHS = N'{maHS}'";
            }

            try
            {
                int kq = DBHelper.Execute(sql);

                if (kq > 0)
                {
                    MessageBox.Show("Lưu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachHocSinh();
                    trangThai = TrangThaiForm.BinhThuong;
                    SetTrangThai(trangThai);
                    XoaTrang();
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu nào được lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHocSinh.CurrentRow == null || dgvHocSinh.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Vui lòng chọn học sinh để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHS = txtMaHS.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHS))
            {
                MessageBox.Show("Không tìm thấy mã học sinh để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult kq = MessageBox.Show(
                $"Bạn có chắc muốn xóa học sinh có mã {maHS} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.No) return;

            string sql = $"DELETE FROM HocSinhs WHERE MaHS = N'{maHS.Replace("'", "''")}'";

            try
            {
                int soDong = DBHelper.Execute(sql);

                if (soDong > 0)
                {
                    MessageBox.Show("Xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachHocSinh();
                    XoaTrang();
                    trangThai = TrangThaiForm.BinhThuong;
                    SetTrangThai(trangThai);
                }
                else
                {
                    MessageBox.Show("Xóa thất bại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa học sinh. " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void XoaTrang()
        {
            txtMaHS.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtTenPH.Clear();
            txtSDTPH.Clear();
            cboGioiTinh.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            trangThai = TrangThaiForm.BinhThuong;
            SetTrangThai(trangThai);

            if (dgvHocSinh.CurrentRow != null && !dgvHocSinh.CurrentRow.IsNewRow)
            {
                int rowIndex = dgvHocSinh.CurrentRow.Index;
                dgvHocSinh_CellClick(dgvHocSinh, new DataGridViewCellEventArgs(0, rowIndex));
            }
            else
            {
                XoaTrang();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            string message = "Bạn có chắc muốn thoát không?";

            if (trangThai == TrangThaiForm.Them || trangThai == TrangThaiForm.Sua)
            {
                message = "Dữ liệu đang nhập chưa được lưu. Bạn có chắc muốn thoát không?";
            }

            DialogResult kq = MessageBox.Show(
                message,
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (kq == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().Replace("'", "''");

            string sql;

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql = @"SELECT MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, TenPhuHuynh, SDTPhuHuynh, TrangThai
                FROM HocSinhs";
            }
            else
            {
                sql = $@"
        SELECT MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, TenPhuHuynh, SDTPhuHuynh, TrangThai
        FROM HocSinhs
        WHERE MaHS LIKE N'%{tuKhoa}%'
           OR HoTen LIKE N'%{tuKhoa}%'";
            }

            dgvHocSinh.DataSource = DBHelper.LoadData(sql);

            if (dgvHocSinh.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy học sinh phù hợp.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
