using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyBanHang
{
    public partial class frmBieuDo : Form
    {
        public frmBieuDo(List<DonHangDTO> danhSachDonHang)
        {
            InitializeComponent();
            HienThiBieuDoCot(danhSachDonHang);
            //HienThiBieuDoTron(danhSachDonHang);
        }

        private void HienThiBieuDoCot(List<DonHangDTO> danhSach)
        {
            var doanhThuTheoNgay = danhSach
                .GroupBy(d => d.NgayDat.HasValue ? d.NgayDat.Value.Date : DateTime.MinValue)
                .Select(g => new
                {
                    Ngay = g.Key,
                    TongTien = g.Sum(x => x.TongTien)
                }).ToList();

            chartCot.Series.Clear();
            Series series = new Series("Doanh thu theo ngày");
            series.ChartType = SeriesChartType.Column;

            foreach (var item in doanhThuTheoNgay)
            {
                series.Points.AddXY(item.Ngay.ToShortDateString(), item.TongTien);
            }

            chartCot.Series.Add(series);
            chartCot.ChartAreas[0].AxisX.Title = "Ngày";
            chartCot.ChartAreas[0].AxisY.Title = "Doanh thu";
        }

        //private void HienThiBieuDoTron(List<DonHangDTO> danhSach)
        //{
        //    // Nhóm theo Ngày Đặt, tính tổng doanh thu mỗi ngày
        //    var doanhThuTheoNgay = danhSach
        //        .GroupBy(d => d.NgayDat.HasValue ? d.NgayDat.Value.Date : DateTime.MinValue)
        //        .Select(g => new
        //        {
        //            Ngay = g.Key,
        //            TongTien = g.Sum(x => x.TongTien)
        //        }).ToList();

        //    chartTron.Series.Clear();
        //    Series series = new Series("Doanh thu theo ngày");
        //    series.ChartType = SeriesChartType.Pie;

        //    // Hiển thị cả doanh thu và phần trăm trên label
        //    series.Label = "#VALX: #VAL{N0}đ (#PERCENT)";
        //    series.LegendText = "#VALX"; // Hiển thị ngày trong legend

        //    foreach (var item in doanhThuTheoNgay)
        //    {
        //        series.Points.AddXY(item.Ngay.ToShortDateString(), item.TongTien);
        //    }

        //    chartTron.Series.Add(series);
        //    chartTron.Legends[0].Enabled = true;
        //}

    }
}
