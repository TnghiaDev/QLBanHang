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
    public partial class frmQuanLyBanHang: Form
    {
        private string tenDangNhap { get; set; }
        private int maLoaiTV;
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        public frmQuanLyBanHang(string TenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = TenDangNhap;
            var thanhVien = db.ThanhViens.FirstOrDefault(tv => tv.TaiKhoan == tenDangNhap);
            if (thanhVien != null)
            {
                maLoaiTV = thanhVien.MaLoaiTV ?? 0;
                PhanQuyen(maLoaiTV);
            }
            LoadData();
        }

        #region Hiển thị dữ liệu
        
        private void LoadData()
        {

        }

        private void PhanQuyen(int maLoaiTV)
        {
            // Mặc định ẩn hết
            danhSachSanPhamToolStripMenuItem.Visible = false;
            loaiSanPhamtoolStripMenuItem.Visible = false;
            quảnLýNhàSảnXuấtToolStripMenuItem.Visible = false;
            quảnLýNhàCungCấpToolStripMenuItem.Visible = false;
            báoCáoThốngKêToolStripMenuItem.Visible = false;
            toolStripMenuItem_QuanLyThanhVien.Visible = false;

            // Admin
            if (maLoaiTV == 1)
            {
                danhSachSanPhamToolStripMenuItem.Visible = true;
                loaiSanPhamtoolStripMenuItem.Visible = true;
                quảnLýNhàSảnXuấtToolStripMenuItem.Visible = true;
                quảnLýNhàCungCấpToolStripMenuItem.Visible = true;
                báoCáoThốngKêToolStripMenuItem.Visible = true;
                toolStripMenuItem_QuanLyThanhVien.Visible = true;
            }
            // Staff
            else if (maLoaiTV == 2)
            {
                danhSachSanPhamToolStripMenuItem.Visible = true;
                loaiSanPhamtoolStripMenuItem.Visible = true;
                báoCáoThốngKêToolStripMenuItem.Visible = true;
            }
            // Các loại khác (Khách...)
            else
            {
                MessageBox.Show("Tài khoản không có quyền truy cập vào hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); // Đóng form chính
            }
        }

        #endregion

        #region Xử lý sự kiện

        private void quảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSanPham frm = new frmSanPham(tenDangNhap);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void loaiSanPhamtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLoaiSanPham frm = new frmLoaiSanPham(tenDangNhap);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void quảnLýNhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyNhaCungCap frm = new frmQuanLyNhaCungCap(tenDangNhap);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void quảnLýNhàSảnXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmQuanLyNhaSanXuat frm = new frmQuanLyNhaSanXuat(tenDangNhap);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void báoCáoThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmThongKe frm = new frmThongKe(tenDangNhap);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void toolStripMenuItem_QuanLyThanhVien_Click(object sender, EventArgs e)
        {
            FrmQuanLyNhanVien frm = new FrmQuanLyNhanVien(tenDangNhap);
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void frmQuanLyBanHang_FormClosing(object sender, FormClosingEventArgs e)
        {
            //this.Close();
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
