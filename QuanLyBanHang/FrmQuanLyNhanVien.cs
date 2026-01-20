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
    public partial class FrmQuanLyNhanVien: Form
    {
        private string tenDangNhap { get; set; }
        private bool isAdding = false;
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        public FrmQuanLyNhanVien(string TenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = TenDangNhap;
            LoadData();
        }

        #region Hiển thị dữ liệu

        private void LoadData()
        {
            LoadNhanVien();
            LoadCauHoi();
            LoadLoaiThanhVien();
        }

        private void IsEnabled()
        {
            isAdding = !isAdding; // Đảo trạng thái

            textBox_TenTaiKhoan.Enabled = isAdding;
            textBox_HoTen.Enabled = isAdding;
            textBox_MatKhau.Enabled = isAdding;
            textBox_DiaChi.Enabled = isAdding;
            textBox_NhapLaiMatKhau.Enabled = isAdding;
            textBox_Email.Enabled = isAdding;
            textBox_SoDienThoai.Enabled = isAdding;
            comboBox_CauHoi.Enabled = isAdding;
            textBox_CauTraLoi.Enabled = isAdding;
            comboBox_TenThanhVien.Enabled = isAdding;

            button_Sua.Enabled = isAdding;
            button_Xoa.Enabled = isAdding;
            button_Luu.Enabled = isAdding;
            button_TimKiem.Enabled = isAdding;

            if (isAdding)
            {
                button_Them.Text = "Thêm";
                ClearFields(); // Xóa trắng ô nhập liệu nếu bạn muốn
            }
            else
            {
                button_Them.Text = "Thêm"; // Reset lại tên nút
            }
        }

        private void ClearFields()
        {
            string empty = string.Empty;
            textBox_TenTaiKhoan.Text = empty;
            textBox_HoTen.Text = empty;
            textBox_MatKhau.Text = empty;
            textBox_DiaChi.Text = empty;
            textBox_NhapLaiMatKhau.Text = empty;
            textBox_Email.Text = empty;
            textBox_SoDienThoai.Text = empty;
            comboBox_CauHoi.SelectedIndex = -1;
            textBox_CauTraLoi.Text = empty;
            comboBox_TenThanhVien.SelectedIndex = -1;
        }

        private void LoadCauHoi()
        {
            comboBox_CauHoi.Items.Clear();

            comboBox_CauHoi.Items.Add("Tên thú cưng đầu tiên của bạn là gì?");
            comboBox_CauHoi.Items.Add("Bạn học trường tiểu học nào?");
            comboBox_CauHoi.Items.Add("Món ăn yêu thích của bạn?");
            comboBox_CauHoi.Items.Add("Bộ phim bạn thích nhất?");
            comboBox_CauHoi.Items.Add("Tên người bạn thân nhất thời thơ ấu?");
            comboBox_CauHoi.Items.Add("Thành phố đầu tiên bạn từng đến?");
        }

        private void LoadLoaiThanhVien()
        {
            try
            {
                var loaiTVs = db.LoaiThanhViens.ToList();
                comboBox_TenThanhVien.DataSource = loaiTVs;
                comboBox_TenThanhVien.DisplayMember = "TenLoai";
                comboBox_TenThanhVien.ValueMember = "MaLoaiTV";
                comboBox_TenThanhVien.SelectedIndex = -1; // Không chọn gì lúc đầu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load loại thành viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhanVien()
        {
            try
            {
                var thanhVienData = from tv in db.ThanhViens
                                    join ltv in db.LoaiThanhViens on tv.MaLoaiTV equals ltv.MaLoaiTV
                                    select new
                                    {
                                        tv.MaThanhVien,
                                        tv.TaiKhoan,
                                        tv.MatKhau,
                                        tv.HoTen,
                                        tv.DiaChi,
                                        tv.Email,
                                        tv.SoDienThoai,
                                        tv.CauHoi,
                                        tv.CauTraLoi,
                                        TenLoaiThanhVien = ltv.TenLoai,
                                        UuDai = ltv.UuDai
                                    };

                dataGridView_QuanLyThanhVien.DataSource = thanhVienData.ToList();

                // Đặt tiêu đề cột (tuỳ ý)
                dataGridView_QuanLyThanhVien.Columns["MaThanhVien"].HeaderText = "Mã TV";
                dataGridView_QuanLyThanhVien.Columns["TaiKhoan"].HeaderText = "Tài Khoản";
                dataGridView_QuanLyThanhVien.Columns["MatKhau"].HeaderText = "Mật Khẩu";
                dataGridView_QuanLyThanhVien.Columns["HoTen"].HeaderText = "Họ Tên";
                dataGridView_QuanLyThanhVien.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                dataGridView_QuanLyThanhVien.Columns["Email"].HeaderText = "Email";
                dataGridView_QuanLyThanhVien.Columns["SoDienThoai"].HeaderText = "SĐT";
                dataGridView_QuanLyThanhVien.Columns["CauHoi"].HeaderText = "Câu Hỏi";
                dataGridView_QuanLyThanhVien.Columns["CauTraLoi"].HeaderText = "Câu Trả Lời";
                dataGridView_QuanLyThanhVien.Columns["TenLoaiThanhVien"].HeaderText = "Loại Thành Viên";
                dataGridView_QuanLyThanhVien.Columns["UuDai"].HeaderText = "Ưu Đãi";

                dataGridView_QuanLyThanhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thành viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Xử lý sự kiện

        private void button_Them_Click(object sender, EventArgs e)
        {
            IsEnabled();
        }

        private void button_Xoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào đang được chọn không
            if (dataGridView_QuanLyThanhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thành viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã thành viên từ dòng đang chọn
            int maThanhVien = (int)dataGridView_QuanLyThanhVien.CurrentRow.Cells["MaThanhVien"].Value;

            // Hỏi xác nhận
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa thành viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Tìm thành viên trong CSDL
                    ThanhVien tv = db.ThanhViens.SingleOrDefault(t => t.MaThanhVien == maThanhVien);
                    if (tv != null)
                    {
                        db.ThanhViens.DeleteOnSubmit(tv);
                        db.SubmitChanges();

                        MessageBox.Show("Xóa thành viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cập nhật lại bảng
                        LoadNhanVien();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thành viên cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa thành viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button_Sua_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào được chọn không
            if (dataGridView_QuanLyThanhVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn thành viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã thành viên đang chọn
            int maThanhVien = (int)dataGridView_QuanLyThanhVien.CurrentRow.Cells["MaThanhVien"].Value;

            try
            {
                // Tìm thành viên trong database
                ThanhVien tv = db.ThanhViens.SingleOrDefault(t => t.MaThanhVien == maThanhVien);
                if (tv != null)
                {
                    // Gán lại các giá trị từ giao diện
                    tv.TaiKhoan = textBox_TenTaiKhoan.Text.Trim();
                    tv.MatKhau = textBox_MatKhau.Text.Trim();
                    tv.HoTen = textBox_HoTen.Text.Trim();
                    tv.DiaChi = textBox_DiaChi.Text.Trim();
                    tv.Email = textBox_Email.Text.Trim();
                    tv.SoDienThoai = textBox_SoDienThoai.Text.Trim();
                    tv.CauHoi = comboBox_CauHoi.Text;
                    tv.CauTraLoi = textBox_CauTraLoi.Text.Trim();
                    tv.MaLoaiTV = (int)comboBox_TenThanhVien.SelectedValue;

                    // Lưu thay đổi
                    db.SubmitChanges();

                    MessageBox.Show("Cập nhật thông tin thành viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVien(); // Cập nhật lại datagridview
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thành viên để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật thành viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_Luu_Click(object sender, EventArgs e)
        {
            if (!isAdding)
                return;

            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(textBox_TenTaiKhoan.Text) ||
                string.IsNullOrWhiteSpace(textBox_MatKhau.Text) ||
                string.IsNullOrWhiteSpace(textBox_NhapLaiMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBox_MatKhau.Text != textBox_NhapLaiMatKhau.Text)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Tạo mới đối tượng thành viên
                ThanhVien tv = new ThanhVien
                {
                    TaiKhoan = textBox_TenTaiKhoan.Text.Trim(),
                    MatKhau = textBox_MatKhau.Text.Trim(),
                    HoTen = textBox_HoTen.Text.Trim(),
                    DiaChi = textBox_DiaChi.Text.Trim(),
                    Email = textBox_Email.Text.Trim(),
                    SoDienThoai = textBox_SoDienThoai.Text.Trim(),
                    CauHoi = comboBox_CauHoi.Text,
                    CauTraLoi = textBox_CauTraLoi.Text.Trim(),
                    MaLoaiTV = (int)comboBox_TenThanhVien.SelectedValue
                };

                // Thêm vào CSDL
                db.ThanhViens.InsertOnSubmit(tv);
                db.SubmitChanges();

                MessageBox.Show("Thêm thành viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Load lại dữ liệu
                LoadNhanVien();
                ClearFields();
                IsEnabled(); // Tắt chế độ thêm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thành viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView_QuanLyThanhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Tránh lỗi khi click vào header
            {
                DataGridViewRow row = dataGridView_QuanLyThanhVien.Rows[e.RowIndex];

                textBox_MaThanhVien.Text = row.Cells["MaThanhVien"].Value?.ToString() ?? "";
                textBox_TenTaiKhoan.Text = row.Cells["TaiKhoan"].Value?.ToString() ?? "";
                textBox_MatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
                textBox_NhapLaiMatKhau.Text = row.Cells["MatKhau"].Value?.ToString() ?? "";
                textBox_HoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                textBox_DiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                textBox_Email.Text = row.Cells["Email"].Value?.ToString() ?? "";
                textBox_SoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                comboBox_CauHoi.Text = row.Cells["CauHoi"].Value?.ToString() ?? "";
                textBox_CauTraLoi.Text = row.Cells["CauTraLoi"].Value?.ToString() ?? "";
                comboBox_TenThanhVien.Text = row.Cells["TenLoaiThanhVien"].Value?.ToString() ?? "";
            }
        }

        private void button_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                int maLoaiTV = -1;
                if (comboBox_TenThanhVien.SelectedValue != null)
                {
                    int.TryParse(comboBox_TenThanhVien.SelectedValue.ToString(), out maLoaiTV);
                }

                var ketQua = from tv in db.ThanhViens
                             join ltv in db.LoaiThanhViens on tv.MaLoaiTV equals ltv.MaLoaiTV
                             where
                                 (string.IsNullOrWhiteSpace(textBox_TenTaiKhoan.Text) || tv.TaiKhoan.Contains(textBox_TenTaiKhoan.Text.Trim())) &&
                                 (string.IsNullOrWhiteSpace(textBox_MatKhau.Text) || tv.MatKhau.Contains(textBox_MatKhau.Text.Trim())) &&
                                 (string.IsNullOrWhiteSpace(textBox_HoTen.Text) || tv.HoTen.Contains(textBox_HoTen.Text.Trim())) &&
                                 (string.IsNullOrWhiteSpace(textBox_DiaChi.Text) || tv.DiaChi.Contains(textBox_DiaChi.Text.Trim())) &&
                                 (string.IsNullOrWhiteSpace(textBox_Email.Text) || tv.Email.Contains(textBox_Email.Text.Trim())) &&
                                 (string.IsNullOrWhiteSpace(textBox_SoDienThoai.Text) || tv.SoDienThoai.Contains(textBox_SoDienThoai.Text.Trim())) &&
                                 (string.IsNullOrWhiteSpace(comboBox_CauHoi.Text) || tv.CauHoi == comboBox_CauHoi.Text) &&
                                 (string.IsNullOrWhiteSpace(textBox_CauTraLoi.Text) || tv.CauTraLoi.Contains(textBox_CauTraLoi.Text.Trim())) &&
                                 (maLoaiTV == -1 || tv.MaLoaiTV == maLoaiTV)
                             select new
                             {
                                 tv.MaThanhVien,
                                 tv.TaiKhoan,
                                 tv.MatKhau,
                                 tv.HoTen,
                                 tv.DiaChi,
                                 tv.Email,
                                 tv.SoDienThoai,
                                 tv.CauHoi,
                                 tv.CauTraLoi,
                                 TenLoaiThanhVien = ltv.TenLoai,
                                 UuDai = ltv.UuDai
                             };

                var ketQuaList = ketQua.ToList();
                dataGridView_QuanLyThanhVien.DataSource = ketQuaList;

                if (!ketQuaList.Any())
                {
                    MessageBox.Show("Không tìm thấy thành viên nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadNhanVien(); // Load lại dữ liệu nếu có lỗi
            }
        }

        #endregion
    }
}