using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmLogin: Form
    {
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        public frmLogin()
        {
            InitializeComponent();
            LoadData();
        }

        #region Hiển thị dữ liệu

        private void LoadData()
        {
            textBox_MatKhau.UseSystemPasswordChar = true;
        }

        private void FieldEmpty()
        {
            string empty = string.Empty;
            textBox_NguoiDung.Text = empty;
            textBox_MatKhau.Text = empty;
            textBox_NguoiDung.Focus();
        }

        #endregion

        #region Xử lý sự kiện 

        private void checkBox_HienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_HienThiMatKhau.Checked)
            {
                textBox_MatKhau.UseSystemPasswordChar = false; // Hiện mật khẩu
            }
            else
            {
                textBox_MatKhau.UseSystemPasswordChar = true;  // Ẩn mật khẩu
            }
        }

        private void button_DangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = textBox_NguoiDung.Text.Trim();
            string matKhau = textBox_MatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tìm kiếm trong bảng ThanhVien
            var thanhVien = db.ThanhViens
                              .FirstOrDefault(tv => tv.TaiKhoan == tenDangNhap && tv.MatKhau == matKhau);

            if (thanhVien != null)
            {
                MessageBox.Show($"Đăng nhập thành công! Chào mừng {thanhVien.HoTen}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Sau này có thể mở form chính, ví dụ:
                frmQuanLyBanHang frm = new frmQuanLyBanHang(tenDangNhap);
                this.Hide();
                frm.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng. Vui lòng thử lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FieldEmpty();
            }
        }

        private void button_NhapLai_Click(object sender, EventArgs e)
        {
            FieldEmpty();
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        #endregion
    }
}
