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
    public partial class frmLoaiSanPham: Form
    {
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        private bool isAdding = false;
        private string tenDangNhap { get; set; }
        public frmLoaiSanPham(string tenDangNhap)
        {
            InitializeComponent();
            LoadData();
            this.tenDangNhap = tenDangNhap;
        }

        #region Hiển thị dữ liệu

        private void LoadData()
        {
            LoadLoaiSanPham();
        }

        private void IsEnabled()
        {
            isAdding = !isAdding; // Đảo trạng thái

            textBox_MaLoaiSP.Enabled = isAdding;
            textBox_TenLoai.Enabled = isAdding;
            textBox_Icon.Enabled = isAdding;
            textBox_BiDanh.Enabled = isAdding;

            btnSua.Enabled = isAdding;
            btnXoa.Enabled = isAdding;
            btnLuu.Enabled = isAdding;
            button_TimKiem.Enabled = isAdding;

            if (isAdding)
            {
                btnThem.Text = "Thêm";
                ClearFields(); // Xóa trắng ô nhập liệu nếu bạn muốn
            }
            else
            {
                btnThem.Text = "Thêm"; // Reset lại tên nút
            }
        }

        private void ClearFields()
        {
            string empty = string.Empty;
            textBox_MaLoaiSP.Text = empty;
            textBox_TenLoai.Text = empty;
            textBox_Icon.Text = empty;
            textBox_BiDanh.Text = empty;
        }

        private void FormatDataGridView()
        {
            dataGridView_LoaiSanPham.Columns["MaLoaiSP"].HeaderText = "Mã Loại SP";
            dataGridView_LoaiSanPham.Columns["TenLoai"].HeaderText = "Tên Loại SP";
            dataGridView_LoaiSanPham.Columns["Icon"].HeaderText = "Icon";
            dataGridView_LoaiSanPham.Columns["BiDanh"].HeaderText = "Bí Danh";

            dataGridView_LoaiSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // tự căn đều cột
        }

        private void LoadLoaiSanPham()
        {
            try
            {
                var loaiSPs = db.LoaiSanPhams.ToList();

                dataGridView_LoaiSanPham.DataSource = loaiSPs.ToList();
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Xử lý sự kiện

        private void btnThem_Click(object sender, EventArgs e)
        {
            IsEnabled();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra mã loại sản phẩm
                if (string.IsNullOrWhiteSpace(textBox_MaLoaiSP.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maLoaiSP = int.Parse(textBox_MaLoaiSP.Text);

                // Tìm loại sản phẩm cần sửa trong DB
                var loaiSP = db.LoaiSanPhams.FirstOrDefault(sp => sp.MaLoaiSP == maLoaiSP);

                if (loaiSP == null)
                {
                    MessageBox.Show("Không tìm thấy loại sản phẩm cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật thông tin
                loaiSP.TenLoai = textBox_TenLoai.Text.Trim();
                loaiSP.Icon = textBox_Icon.Text.Trim();
                loaiSP.BiDanh = textBox_BiDanh.Text.Trim();

                db.SubmitChanges();

                MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoaiSanPham();  // Làm mới dữ liệu
                ClearFields();      // Xóa trắng các ô nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật loại sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem người dùng đã chọn loại sản phẩm chưa
                if (string.IsNullOrWhiteSpace(textBox_MaLoaiSP.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy mã loại sản phẩm
                int maLoaiSP = int.Parse(textBox_MaLoaiSP.Text);

                // Tìm loại sản phẩm trong DB
                var loaiSP = db.LoaiSanPhams.FirstOrDefault(sp => sp.MaLoaiSP == maLoaiSP);

                if (loaiSP == null)
                {
                    MessageBox.Show("Không tìm thấy loại sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa loại sản phẩm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                    return;

                // Xóa và lưu
                db.LoaiSanPhams.DeleteOnSubmit(loaiSP);
                db.SubmitChanges();

                MessageBox.Show("Xóa loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoaiSanPham();  // Cập nhật lại DataGridView
                ClearFields();      // Xóa trắng các ô nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa loại sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu bắt buộc
                if (string.IsNullOrWhiteSpace(textBox_TenLoai.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng mới
                LoaiSanPham newLoaiSP = new LoaiSanPham
                {
                    TenLoai = textBox_TenLoai.Text.Trim(),
                    Icon = textBox_Icon.Text.Trim(),
                    BiDanh = textBox_BiDanh.Text.Trim()
                };

                // Thêm vào DB
                db.LoaiSanPhams.InsertOnSubmit(newLoaiSP);
                db.SubmitChanges();

                MessageBox.Show("Thêm loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reload lại DataGridView
                LoadLoaiSanPham();
                ClearFields();
                IsEnabled(); // Về trạng thái ban đầu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các ô tìm kiếm
                string maLoaiSPText = textBox_MaLoaiSP.Text.Trim();
                string tenLoaiText = textBox_TenLoai.Text.Trim();
                string iconText = textBox_Icon.Text.Trim();
                string biDanhText = textBox_BiDanh.Text.Trim();

                // Truy vấn LINQ với các điều kiện tìm kiếm
                var query = db.LoaiSanPhams.Where(loaiSP =>
                    (string.IsNullOrEmpty(maLoaiSPText) || loaiSP.MaLoaiSP.ToString().Contains(maLoaiSPText)) &&
                    (string.IsNullOrEmpty(tenLoaiText) || loaiSP.TenLoai.Contains(tenLoaiText)) &&
                    (string.IsNullOrEmpty(iconText) || loaiSP.Icon.Contains(iconText)) &&
                    (string.IsNullOrEmpty(biDanhText) || loaiSP.BiDanh.Contains(biDanhText))
                ).ToList();

                // Hiển thị kết quả
                dataGridView_LoaiSanPham.DataSource = query;
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_LoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo click đúng dòng (không phải tiêu đề)
            {
                DataGridViewRow row = dataGridView_LoaiSanPham.Rows[e.RowIndex];

                textBox_MaLoaiSP.Text = row.Cells["MaLoaiSP"].Value?.ToString();
                textBox_TenLoai.Text = row.Cells["TenLoai"].Value?.ToString();
                textBox_Icon.Text = row.Cells["Icon"].Value?.ToString();
                textBox_BiDanh.Text = row.Cells["BiDanh"].Value?.ToString();
            }
        }

        #endregion
    }
}
