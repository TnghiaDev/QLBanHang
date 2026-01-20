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
    public partial class frmSanPham: Form
    {
        private string tenDangNhap { get; set; }
        private bool isAdding = false;
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        public frmSanPham(string TenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = TenDangNhap;
            LoadData();
        }

        #region Hiển thị dữ liệu
        
        private void LoadData()
        {
            LoadSanPham();
            LoadLoaiSanPham();
            LoadNSX();
        }

        private void IsEnabled()
        {
            isAdding = !isAdding; // Đảo trạng thái

            txtTenSP.Enabled = isAdding;
            numericUpDown_GiaBan.Enabled = isAdding;
            cboLoaiSP.Enabled = isAdding;
            numericUpDown_SoLuong.Enabled = isAdding;
            cboNSX.Enabled = isAdding;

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
            txtTenSP.Text = "";
            numericUpDown_GiaBan.Text = "";
            cboLoaiSP.SelectedIndex = -1;
            numericUpDown_SoLuong.Text = "";
            cboNSX.SelectedIndex = -1;
        }

        private void FormatDataGridView()
        {
            dataGridView_SanPham.Columns["MaSP"].HeaderText = "Mã SP";
            dataGridView_SanPham.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
            dataGridView_SanPham.Columns["DonGia"].HeaderText = "Đơn Giá";
            dataGridView_SanPham.Columns["NgayCapNhat"].HeaderText = "Ngày Cập Nhật";
            dataGridView_SanPham.Columns["SoLuongTon"].HeaderText = "Số Lượng Tồn";
            dataGridView_SanPham.Columns["SoLuotMua"].HeaderText = "Số Lượt Mua";
            dataGridView_SanPham.Columns["LuotXem"].HeaderText = "Lượt Xem";
            dataGridView_SanPham.Columns["TenLoaiSanPham"].HeaderText = "Tên loại sản phẩm";
            dataGridView_SanPham.Columns["TenNhaSanXuat"].HeaderText = "Tên nhà sản xuất";

            dataGridView_SanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // tự căn đều cột
        }

        private void LoadSanPham()
        {
            try
            {
                var sanPhams = from sp in db.SanPhams
                               join lsp in db.LoaiSanPhams on sp.MaLoaiSP equals lsp.MaLoaiSP
                               join nsx in db.NhaSanXuats on sp.MaNSX equals nsx.MaNSX
                               where sp.DaXoa == false || sp.DaXoa == null
                               select new
                               {
                                   sp.MaSP,
                                   sp.TenSP,
                                   sp.DonGia,
                                   sp.NgayCapNhat,
                                   sp.SoLuongTon,
                                   sp.SoLuotMua,
                                   sp.LuotXem,
                                   TenLoaiSanPham = lsp.TenLoai,   // Thêm
                                   TenNhaSanXuat = nsx.TenNSX       // Thêm
                               };

                dataGridView_SanPham.DataSource = sanPhams.ToList();
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLoaiSanPham()
        {
            try
            {
                var loaiSPs = db.LoaiSanPhams.ToList();
                loaiSPs.Insert(0, new LoaiSanPham { MaLoaiSP = 0, TenLoai = "-- Tất cả --" });
                cboLoaiSP.DataSource = loaiSPs;
                cboLoaiSP.DisplayMember = "TenLoai";
                cboLoaiSP.ValueMember = "MaLoaiSP";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại sản phẩm: " + ex.Message);
            }
        }

        private void LoadNSX()
        {
            try
            {
                var nsxs = db.NhaSanXuats.ToList();
                nsxs.Insert(0, new NhaSanXuat { MaNSX = 0, TenNSX = "-- Tất cả --" });
                cboNSX.DataSource = nsxs;
                cboNSX.DisplayMember = "TenNSX";
                cboNSX.ValueMember = "MaNSX";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhà sản xuất: " + ex.Message);
            }
        }

        #endregion

        #region Xử lý sự kiện

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!isAdding)
            {
                MessageBox.Show("Vui lòng bấm nút 'Thêm' trước khi lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtTenSP.Text) ||
                string.IsNullOrWhiteSpace(numericUpDown_GiaBan.Text) ||
                string.IsNullOrWhiteSpace(numericUpDown_SoLuong.Text) ||
                cboLoaiSP.SelectedIndex == -1 || cboNSX.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SanPham sp = new SanPham();
                sp.TenSP = txtTenSP.Text.Trim();
                sp.DonGia = decimal.Parse(numericUpDown_GiaBan.Text.Trim());
                sp.NgayCapNhat = DateTime.Now;  // Tự động lấy ngày giờ hiện tại
                sp.SoLuongTon = int.Parse(numericUpDown_SoLuong.Text.Trim());
                sp.SoLuotMua = 0;
                sp.LuotXem = 0;
                sp.LuotBinhChon = 0;
                sp.LuotBinhLuan = 0;
                sp.Moi = 1; // Có thể gán 1 cho sản phẩm mới (bạn điều chỉnh nếu cần)
                sp.MaLoaiSP = Convert.ToInt32(cboLoaiSP.SelectedValue);
                sp.MaNSX = Convert.ToInt32(cboNSX.SelectedValue);
                sp.DaXoa = false;
                sp.CauHinh = "";
                sp.MoTa = "";
                sp.HinhAnh = "";
                sp.HinhAnh1 = "";
                sp.HinhAnh2 = "";
                sp.HinhAnh3 = "";
                sp.HinhAnh4 = "";

                db.SanPhams.InsertOnSubmit(sp);
                db.SubmitChanges();

                MessageBox.Show("Lưu sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reload lại DataGridView
                LoadSanPham();
                ClearFields();
                IsEnabled(); // Tự động khóa lại sau khi lưu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView_SanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hỏi người dùng xác nhận
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Lấy ID sản phẩm từ dòng được chọn
                    int maSP = Convert.ToInt32(dataGridView_SanPham.CurrentRow.Cells["MaSP"].Value);

                    // Tìm sản phẩm trong database
                    SanPham sp = db.SanPhams.SingleOrDefault(s => s.MaSP == maSP);

                    if (sp != null)
                    {
                        db.SanPhams.DeleteOnSubmit(sp);
                        db.SubmitChanges();

                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Reload lại DataGridView
                        LoadSanPham();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView_SanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtTenSP.Text) ||
                string.IsNullOrWhiteSpace(numericUpDown_GiaBan.Text) ||
                string.IsNullOrWhiteSpace(numericUpDown_SoLuong.Text) ||
                cboLoaiSP.SelectedIndex == -1 || cboNSX.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin trước khi sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Lấy MaSP từ dòng được chọn
                int maSP = Convert.ToInt32(dataGridView_SanPham.CurrentRow.Cells["MaSP"].Value);

                // Tìm sản phẩm trong database
                SanPham sp = db.SanPhams.SingleOrDefault(s => s.MaSP == maSP);

                if (sp != null)
                {
                    // Cập nhật thông tin mới
                    sp.TenSP = txtTenSP.Text.Trim();
                    sp.DonGia = decimal.Parse(numericUpDown_GiaBan.Text.Trim());
                    sp.SoLuongTon = int.Parse(numericUpDown_SoLuong.Text.Trim());
                    sp.MaLoaiSP = Convert.ToInt32(cboLoaiSP.SelectedValue);
                    sp.MaNSX = Convert.ToInt32(cboNSX.SelectedValue);
                    sp.NgayCapNhat = DateTime.Now; // Cập nhật ngày chỉnh sửa

                    // Nếu có các trường khác cần sửa, bạn cũng gán ở đây

                    db.SubmitChanges();

                    MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reload lại DataGridView
                    LoadSanPham();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_TimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenSP = txtTenSP.Text.Trim().ToLower();
                int maLoaiSP = (int)cboLoaiSP.SelectedValue;
                int maNSX = (int)cboNSX.SelectedValue;

                var sanPhams = from sp in db.SanPhams
                               join lsp in db.LoaiSanPhams on sp.MaLoaiSP equals lsp.MaLoaiSP
                               join nsx in db.NhaSanXuats on sp.MaNSX equals nsx.MaNSX
                               where (sp.DaXoa == false || sp.DaXoa == null)
                                     && (string.IsNullOrEmpty(tenSP) || sp.TenSP.ToLower().Contains(tenSP))
                                     && (maLoaiSP == 0 || sp.MaLoaiSP == maLoaiSP)
                                     && (maNSX == 0 || sp.MaNSX == maNSX)
                               select new
                               {
                                   sp.MaSP,
                                   sp.TenSP,
                                   sp.DonGia,
                                   sp.NgayCapNhat,
                                   sp.SoLuongTon,
                                   sp.SoLuotMua,
                                   sp.LuotXem,
                                   TenLoaiSanPham = lsp.TenLoai,
                                   TenNhaSanXuat = nsx.TenNSX
                               };

                dataGridView_SanPham.DataSource = sanPhams.ToList();
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            IsEnabled();
        }

        private void dataGridView_SanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // đảm bảo click đúng dòng (không phải tiêu đề)
            {
                DataGridViewRow row = dataGridView_SanPham.Rows[e.RowIndex];

                // Gán dữ liệu lên các control
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
                numericUpDown_GiaBan.Value = row.Cells["DonGia"].Value != null ? Convert.ToDecimal(row.Cells["DonGia"].Value) : 0;
                numericUpDown_SoLuong.Value = row.Cells["SoLuongTon"].Value != null ? Convert.ToDecimal(row.Cells["SoLuongTon"].Value) : 0;

                // Xử lý chọn đúng Loại sản phẩm và Nhà sản xuất
                string tenLoaiSanPham = row.Cells["TenLoaiSanPham"].Value?.ToString();
                string tenNhaSanXuat = row.Cells["TenNhaSanXuat"].Value?.ToString();

                // Tìm vị trí trong ComboBox
                if (!string.IsNullOrEmpty(tenLoaiSanPham))
                {
                    int indexLoai = cboLoaiSP.FindStringExact(tenLoaiSanPham);
                    cboLoaiSP.SelectedIndex = indexLoai;
                }
                else
                {
                    cboLoaiSP.SelectedIndex = -1;
                }

                if (!string.IsNullOrEmpty(tenNhaSanXuat))
                {
                    int indexNSX = cboNSX.FindStringExact(tenNhaSanXuat);
                    cboNSX.SelectedIndex = indexNSX;
                }
                else
                {
                    cboNSX.SelectedIndex = -1;
                }
            }
        }

        private void button_BieuDo_Click(object sender, EventArgs e)
        {
            var danhSachSanPham = ((IEnumerable<dynamic>)dataGridView_SanPham.DataSource).ToList();
            frmBieuDoSanPham bieuDoForm = new frmBieuDoSanPham(danhSachSanPham);
            bieuDoForm.ShowDialog();
        }

        #endregion

    }
}