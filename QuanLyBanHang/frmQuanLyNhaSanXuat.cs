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
    public partial class frmQuanLyNhaSanXuat: Form
    {
        private string tenDangNhap { get; set; }
        private bool isAdding = false;
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        public frmQuanLyNhaSanXuat(string TenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = TenDangNhap;
            LoadData();
        }

        #region Hiển thị dữ liệu

        private void LoadData()
        {
            LoadNhaSanXuat();
        }

        private void IsEnabled()
        {
            isAdding = !isAdding; // Đảo trạng thái

            textBox_MaNSX.Enabled = isAdding;
            textBox_TenNSX.Enabled = isAdding;
            textBox_ThongTin.Enabled = isAdding;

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
            textBox_MaNSX.Text = empty;
            textBox_TenNSX.Text = empty;
            textBox_ThongTin.Text = empty;
        }

        private void FormatDataGridView()
        {
            dataGridView_NhaSanXuat.Columns["MaNSX"].HeaderText = "Mã NSX";
            dataGridView_NhaSanXuat.Columns["TenNSX"].HeaderText = "Tên NSX";
            dataGridView_NhaSanXuat.Columns["ThongTin"].HeaderText = "Thông tin";

            dataGridView_NhaSanXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // tự căn đều cột
        }

        private void LoadNhaSanXuat()
        {
            try
            {
                var NSXs = db.NhaSanXuats.ToList();

                dataGridView_NhaSanXuat.DataSource = NSXs.ToList();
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
            if (string.IsNullOrWhiteSpace(textBox_MaNSX.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà sản xuất cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox_TenNSX.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà sản xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int maNSX = int.Parse(textBox_MaNSX.Text.Trim());

                // Tìm nhà sản xuất trong DB
                NhaSanXuat nsx = db.NhaSanXuats.SingleOrDefault(x => x.MaNSX == maNSX);

                if (nsx != null)
                {
                    // Cập nhật thông tin
                    nsx.TenNSX = textBox_TenNSX.Text.Trim();
                    nsx.ThongTin = textBox_ThongTin.Text.Trim();

                    db.SubmitChanges();

                    MessageBox.Show("Sửa nhà sản xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadNhaSanXuat();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhà sản xuất để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa nhà sản xuất: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView_NhaSanXuat.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà sản xuất cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà sản xuất này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                // Lấy MaNCC từ dòng được chọn
                int maNSX = Convert.ToInt32(dataGridView_NhaSanXuat.CurrentRow.Cells["MaNSX"].Value);

                // Tìm nhà sản xuất trong CSDL
                NhaSanXuat nsx = db.NhaSanXuats.SingleOrDefault(n => n.MaNSX == maNSX);

                if (nsx != null)
                {
                    db.NhaSanXuats.DeleteOnSubmit(nsx);
                    db.SubmitChanges();

                    MessageBox.Show("Xóa nhà sản xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadNhaSanXuat();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhà sản xuất để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhà sản xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(textBox_TenNSX.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà sản xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Tạo mới đối tượng nhà sản xuất
                NhaSanXuat nsx = new NhaSanXuat
                {
                    TenNSX = textBox_TenNSX.Text.Trim(),
                    ThongTin = textBox_ThongTin.Text.Trim()
                };

                // Thêm vào DB
                db.NhaSanXuats.InsertOnSubmit(nsx);
                db.SubmitChanges();

                MessageBox.Show("Lưu nhà sản xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadNhaSanXuat();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu nhà sản xuất: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các ô tìm kiếm
                string maNSXText = textBox_MaNSX.Text.Trim();
                string tenNSXText = textBox_TenNSX.Text.Trim();
                string thongTinText = textBox_ThongTin.Text.Trim();

                // Truy vấn LINQ với các điều kiện tìm kiếm
                var query = db.NhaSanXuats.Where(nsx =>
                    (string.IsNullOrEmpty(maNSXText) || nsx.MaNSX.ToString().Contains(maNSXText)) &&
                    (string.IsNullOrEmpty(tenNSXText) || nsx.TenNSX.Contains(tenNSXText)) &&
                    (string.IsNullOrEmpty(thongTinText) || nsx.ThongTin.Contains(thongTinText))
                ).ToList();

                // Hiển thị kết quả
                dataGridView_NhaSanXuat.DataSource = query;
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

        private void dataGridView_NhaSanXuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo click đúng dòng (không phải tiêu đề)
            {
                DataGridViewRow row = dataGridView_NhaSanXuat.Rows[e.RowIndex];

                textBox_MaNSX.Text = row.Cells["MaNSX"].Value?.ToString();
                textBox_TenNSX.Text = row.Cells["TenNSX"].Value?.ToString();
                textBox_ThongTin.Text = row.Cells["ThongTin"].Value?.ToString();
            }
        }

        #endregion
    }
}