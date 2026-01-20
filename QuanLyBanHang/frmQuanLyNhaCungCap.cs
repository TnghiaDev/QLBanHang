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
    public partial class frmQuanLyNhaCungCap: Form
    {
        private string tenDangNhap { get; set; }
        private bool isAdding = false;
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        public frmQuanLyNhaCungCap(string tenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = tenDangNhap;
            LoadData();
        }

        #region Hiển thị dự liệu

        private void LoadData()
        {
            LoadNCC();
        }

        private void IsEnabled()
        {
            isAdding = !isAdding; // Đảo trạng thái

            textBox_TenNCC.Enabled = isAdding;
            textBox_DiaChi.Enabled = isAdding;
            textBox_Email.Enabled = isAdding;
            textBox_SDT.Enabled = isAdding;
            textBox_Fax.Enabled = isAdding;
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
            textBox_TenNCC.Text = empty;
            textBox_DiaChi.Text = empty;
            textBox_Email.Text = empty;
            textBox_SDT.Text = empty;
            textBox_Fax.Text = empty;
        }

        private void FormatDataGridView()
        {
            dataGridView_NhaCungCap.Columns["MaNCC"].HeaderText = "Mã NCC";
            dataGridView_NhaCungCap.Columns["TenNCC"].HeaderText = "Tên NCC";
            dataGridView_NhaCungCap.Columns["DiaChi"].HeaderText = "Địa Chỉ";
            dataGridView_NhaCungCap.Columns["Email"].HeaderText = "Email";
            dataGridView_NhaCungCap.Columns["SoDienThoai"].HeaderText = "SĐT";
            dataGridView_NhaCungCap.Columns["Fax"].HeaderText = "Fax";

            dataGridView_NhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // tự căn đều cột
        }

        private void LoadNCC()
        {
            try
            {
                var nhaCungCaps = db.NhaCungCaps.ToList();

                dataGridView_NhaCungCap.DataSource = nhaCungCaps.ToList();
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Xử lý sự kiện

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox_TenNCC.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (isAdding)
                {
                    // Thêm mới nhà cung cấp
                    NhaCungCap ncc = new NhaCungCap
                    {
                        TenNCC = textBox_TenNCC.Text.Trim(),
                        DiaChi = textBox_DiaChi.Text.Trim(),
                        Email = textBox_Email.Text.Trim(),
                        SoDienThoai = textBox_SDT.Text.Trim(),
                        Fax = textBox_Fax.Text.Trim()
                    };

                    db.NhaCungCaps.InsertOnSubmit(ncc);
                    db.SubmitChanges();

                    MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Cập nhật nhà cung cấp
                    if (dataGridView_NhaCungCap.CurrentRow != null)
                    {
                        int maNCC = Convert.ToInt32(dataGridView_NhaCungCap.CurrentRow.Cells["MaNCC"].Value);
                        NhaCungCap nccUpdate = db.NhaCungCaps.FirstOrDefault(n => n.MaNCC == maNCC);

                        if (nccUpdate != null)
                        {
                            nccUpdate.TenNCC = textBox_TenNCC.Text.Trim();
                            nccUpdate.DiaChi = textBox_DiaChi.Text.Trim();
                            nccUpdate.Email = textBox_Email.Text.Trim();
                            nccUpdate.SoDienThoai = textBox_SDT.Text.Trim();
                            nccUpdate.Fax = textBox_Fax.Text.Trim();

                            db.SubmitChanges();

                            MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

                LoadNCC(); // Tải lại danh sách
                ClearFields();
                IsEnabled(); // Khóa lại control
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView_NhaCungCap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(textBox_TenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Lấy MaNCC từ dòng được chọn
                int maNCC = Convert.ToInt32(dataGridView_NhaCungCap.CurrentRow.Cells["MaNCC"].Value);

                // Tìm nhà cung cấp trong database
                NhaCungCap ncc = db.NhaCungCaps.SingleOrDefault(n => n.MaNCC == maNCC);

                if (ncc != null)
                {
                    // Cập nhật thông tin mới
                    ncc.TenNCC = textBox_TenNCC.Text.Trim();
                    ncc.DiaChi = textBox_DiaChi.Text.Trim();
                    ncc.Email = textBox_Email.Text.Trim();
                    ncc.SoDienThoai = textBox_SDT.Text.Trim();
                    ncc.Fax = textBox_Fax.Text.Trim();

                    db.SubmitChanges();

                    MessageBox.Show("Sửa thông tin nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadNCC();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa nhà cung cấp: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView_NhaCungCap.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                // Lấy MaNCC từ dòng được chọn
                int maNCC = Convert.ToInt32(dataGridView_NhaCungCap.CurrentRow.Cells["MaNCC"].Value);

                // Tìm nhà cung cấp trong CSDL
                NhaCungCap ncc = db.NhaCungCaps.SingleOrDefault(n => n.MaNCC == maNCC);

                if (ncc != null)
                {
                    db.NhaCungCaps.DeleteOnSubmit(ncc);
                    db.SubmitChanges();

                    MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadNCC();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                var query = db.NhaCungCaps.AsQueryable();

                if (!string.IsNullOrWhiteSpace(textBox_MaNhaCungCap.Text))
                {
                    int maNCC;
                    if (int.TryParse(textBox_MaNhaCungCap.Text, out maNCC))
                    {
                        query = query.Where(n => n.MaNCC == maNCC);
                    }
                    else
                    {
                        MessageBox.Show("Mã nhà cung cấp phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (!string.IsNullOrWhiteSpace(textBox_TenNCC.Text))
                {
                    query = query.Where(n => n.TenNCC.Contains(textBox_TenNCC.Text.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(textBox_DiaChi.Text))
                {
                    query = query.Where(n => n.DiaChi.Contains(textBox_DiaChi.Text.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(textBox_Email.Text))
                {
                    query = query.Where(n => n.Email.Contains(textBox_Email.Text.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(textBox_SDT.Text))
                {
                    query = query.Where(n => n.SoDienThoai.Contains(textBox_SDT.Text.Trim()));
                }

                if (!string.IsNullOrWhiteSpace(textBox_Fax.Text))
                {
                    query = query.Where(n => n.Fax.Contains(textBox_Fax.Text.Trim()));
                }

                var ketQua = query.ToList();

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhà cung cấp nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dataGridView_NhaCungCap.DataSource = ketQua;
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            IsEnabled();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_NhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo click đúng dòng (không phải tiêu đề)
            {
                DataGridViewRow row = dataGridView_NhaCungCap.Rows[e.RowIndex];

                textBox_TenNCC.Text = row.Cells["TenNCC"].Value?.ToString(); ;
                textBox_DiaChi.Text = row.Cells["DiaChi"].Value?.ToString(); ;
                textBox_Email.Text = row.Cells["Email"].Value?.ToString(); ;
                textBox_SDT.Text = row.Cells["SoDienThoai"].Value?.ToString(); ;
                textBox_Fax.Text = row.Cells["Fax"].Value?.ToString(); ;
            }
        }

        #endregion
    }
}
