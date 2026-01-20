using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyBanHang
{
    public partial class frmBieuDoSanPham : Form
    {
        public frmBieuDoSanPham(List<dynamic> sanPhams)
        {
            InitializeComponent();
            //LoadChart(sanPhams);
            LoadPieChart(sanPhams);
        }

        //private void LoadChart(List<dynamic> sanPhams)
        //{
        //    chartSanPham.Series.Clear();
        //    chartSanPham.ChartAreas.Clear();
        //    chartSanPham.Titles.Clear();
        //    chartSanPham.Legends.Clear();

        //    // Tạo vùng biểu đồ
        //    ChartArea chartArea = new ChartArea("MainArea");
        //    chartArea.AxisX.LabelStyle.Angle = -45; // Xoay tên sản phẩm
        //    chartArea.AxisX.Interval = 1;
        //    chartArea.AxisX.Title = "Sản phẩm";
        //    chartArea.AxisY.Title = "Số lượt mua";
        //    chartSanPham.ChartAreas.Add(chartArea);

        //    // Chọn Top 10 sản phẩm có lượt mua cao nhất
        //    var topSanPhams = sanPhams
        //                        .OrderByDescending(sp => sp.SoLuotMua)
        //                        .Take(10)
        //                        .ToList();

        //    Series series = new Series("Số Lượt Mua")
        //    {
        //        ChartType = SeriesChartType.Column,
        //        Font = new System.Drawing.Font("Times New Roman", 10, System.Drawing.FontStyle.Bold),
        //        Color = System.Drawing.Color.CornflowerBlue,
        //        IsValueShownAsLabel = true // Hiện giá trị trên đầu cột
        //    };

        //    foreach (var sp in topSanPhams)
        //    {
        //        series.Points.AddXY(sp.TenSP, sp.SoLuotMua);
        //    }

        //    chartSanPham.Series.Add(series);

        //    chartSanPham.Titles.Add("Top 10 Sản Phẩm Có Lượt Mua Cao Nhất");
        //}

        private void LoadPieChart(List<dynamic> sanPhams)
        {
            chartTron.Series.Clear();
            chartTron.ChartAreas.Clear();
            chartTron.Titles.Clear();
            chartTron.Legends.Clear();

            // Tạo vùng biểu đồ
            ChartArea chartArea = new ChartArea("MainArea");
            chartTron.ChartAreas.Add(chartArea);

            // Tạo legend (chú thích)
            Legend legend = new Legend("Legend");
            legend.Docking = Docking.Right;
            chartTron.Legends.Add(legend);

            // Chọn Top 5 hoặc tất cả sản phẩm có số lượng tồn > 0
            var validSanPhams = sanPhams
                                    .Where(sp => sp.SoLuongTon > 0)
                                    .OrderByDescending(sp => sp.SoLuongTon)
                                    .Take(5)
                                    .ToList();

            Series pieSeries = new Series("Tỉ lệ tồn kho")
            {
                ChartType = SeriesChartType.Pie,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular),
                IsValueShownAsLabel = true,
                LabelFormat = "{P0}" // Hiển thị phần trăm
            };

            foreach (var sp in validSanPhams)
            {
                pieSeries.Points.AddXY(sp.TenSP, sp.SoLuongTon);
            }

            chartTron.Series.Add(pieSeries);

            chartTron.Titles.Add("Tỉ Lệ Tồn Kho Theo Sản Phẩm");
        }
    }
}