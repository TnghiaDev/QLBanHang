using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace QuanLyBanHang
{
    public partial class frmThongKe: Form
    {
        QuanLyBanHangDataContext db = new QuanLyBanHangDataContext();
        private string tenDangNhap { get; set; }
        private int pageSize = 10; // Số dòng mỗi trang
        private int currentPage = 1; // Trang hiện tại
        private int totalPages = 0; // Tổng số trang
        private List<DonHangDTO> danhSachDonHang;

        public frmThongKe(string TenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = TenDangNhap;

            // Gán ngày đầu tháng và cuối tháng hiện tại
            DateTime today = DateTime.Today;
            DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            dtpkFromDate.Value = firstDayOfMonth;
            dtpk_ToDate.Value = lastDayOfMonth;

            LoadData();
        }

        #region Hiển thị dữ liệu

        private void LoadData()
        {
            LoadThongKe();
        }

        private void FormatDataGridView()
        {
            dtgv_Bill.Columns["MaDDH"].HeaderText = "Mã Đơn Hàng";
            dtgv_Bill.Columns["NgayDat"].HeaderText = "Ngày Đặt";
            dtgv_Bill.Columns["TenKH"].HeaderText = "Tên Khách Hàng";
            dtgv_Bill.Columns["TongTien"].HeaderText = "Tổng Tiền";
            dtgv_Bill.Columns["TinhTrangGiaoHang"].HeaderText = "Tình Trạng Giao Hàng";
            dtgv_Bill.Columns["DaThanhToan"].HeaderText = "Thông tin";

            dtgv_Bill.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // tự căn đều cột
        }

        private void LoadThongKe()
        {
            DateTime fromDate = dtpkFromDate.Value.Date;
            DateTime toDate = dtpk_ToDate.Value.Date;

            danhSachDonHang = (from ddh in db.DonDatHangs
                               join kh in db.KhachHangs on ddh.MaKH equals kh.MaKH
                               where (ddh.DaXoa == false || ddh.DaXoa == null)
                                     && ddh.NgayDat >= fromDate
                                     && ddh.NgayDat <= toDate
                               select new DonHangDTO
                               {
                                   MaDDH = ddh.MaDDH,
                                   NgayDat = ddh.NgayDat,
                                   TenKH = kh.TenKH,
                                   TongTien = db.ChiTietDonDatHangs
                                               .Where(ct => ct.MaDDH == ddh.MaDDH)
                                               .Sum(ct => (decimal?)ct.SoLuong * ct.Dongia) ?? 0,
                                   TinhTrangGiaoHang = ddh.TinhTrangGiaoHang == true ? "Đã giao" : "Chưa giao",
                                   DaThanhToan = ddh.DaThanhToan == true ? "Đã thanh toán" : "Chưa thanh toán"
                               }).ToList();

            totalPages = (int)Math.Ceiling(danhSachDonHang.Count / (double)pageSize);
            currentPage = 1;
            LoadPage(currentPage);
        }

        private void LoadPage(int pageNumber)
        {
            var dataPage = danhSachDonHang
                            .Skip((pageNumber - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

            dtgv_Bill.DataSource = dataPage;
            FormatDataGridView();
            txt_HienThiSoTrang.Text = $"Trang {currentPage}/{totalPages}";
        }

        #endregion

        #region Xử lý sự kiện

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void btn_TrangCuoi_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadPage(currentPage);
        }

        private void btn_TrangKe_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadPage(currentPage);
            }
        }

        private void txt_HienThiSoTrang_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_TrangTruoc_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadPage(currentPage);
            }
        }

        private void btn_TrangDau_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadPage(currentPage);
        }

        private void button_BieuDo_Click(object sender, EventArgs e)
        {
            frmBieuDo formBieuDo = new frmBieuDo(danhSachDonHang);
            formBieuDo.ShowDialog();
        }

        private void button_XuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application excelApp = new Excel.Application();
                if (excelApp == null)
                {
                    MessageBox.Show("Không thể khởi động Excel!");
                    return;
                }

                excelApp.Visible = false;
                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = workbook.Sheets[1];
                worksheet.Name = "ThongKeDonHang";

                // Đặt font toàn bộ sheet
                worksheet.Cells.Font.Name = "Times New Roman";
                worksheet.Cells.Font.Size = 13;

                // Xuất tiêu đề cột
                for (int i = 0; i < dtgv_Bill.Columns.Count; i++)
                {
                    Excel.Range headerCell = worksheet.Cells[1, i + 1];
                    headerCell.Value = dtgv_Bill.Columns[i].HeaderText;
                    headerCell.Font.Bold = true;
                }

                // Xuất dữ liệu
                for (int i = 0; i < dtgv_Bill.Rows.Count; i++)
                {
                    for (int j = 0; j < dtgv_Bill.Columns.Count; j++)
                    {
                        object value = dtgv_Bill.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 2, j + 1] = value?.ToString() ?? "";
                    }
                }

                // Tự động giãn cột
                worksheet.Columns.AutoFit();

                // Lưu file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel Workbook|*.xlsx";
                saveDialog.Title = "Lưu file Excel";
                saveDialog.FileName = "ThongKeDonHang.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveDialog.FileName);
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                workbook.Close(false);
                excelApp.Quit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
            }
        }

        #endregion
    }
}