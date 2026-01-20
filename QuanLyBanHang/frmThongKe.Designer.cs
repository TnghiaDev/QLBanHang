namespace QuanLyBanHang
{
    partial class frmThongKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThongKe));
            this.panel_ThongKe = new System.Windows.Forms.Panel();
            this.button_XuatExcel = new System.Windows.Forms.Button();
            this.button_BieuDo = new System.Windows.Forms.Button();
            this.dtpk_ToDate = new System.Windows.Forms.DateTimePicker();
            this.btn_ThongKe = new System.Windows.Forms.Button();
            this.btn_TrangCuoi = new System.Windows.Forms.Button();
            this.btn_TrangKe = new System.Windows.Forms.Button();
            this.dtpkFromDate = new System.Windows.Forms.DateTimePicker();
            this.txt_HienThiSoTrang = new System.Windows.Forms.TextBox();
            this.btn_TrangTruoc = new System.Windows.Forms.Button();
            this.dtgv_Bill = new System.Windows.Forms.DataGridView();
            this.btn_TrangDau = new System.Windows.Forms.Button();
            this.panel_ThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_Bill)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_ThongKe
            // 
            this.panel_ThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_ThongKe.Controls.Add(this.button_XuatExcel);
            this.panel_ThongKe.Controls.Add(this.button_BieuDo);
            this.panel_ThongKe.Controls.Add(this.dtpk_ToDate);
            this.panel_ThongKe.Controls.Add(this.btn_ThongKe);
            this.panel_ThongKe.Controls.Add(this.btn_TrangCuoi);
            this.panel_ThongKe.Controls.Add(this.btn_TrangKe);
            this.panel_ThongKe.Controls.Add(this.dtpkFromDate);
            this.panel_ThongKe.Controls.Add(this.txt_HienThiSoTrang);
            this.panel_ThongKe.Controls.Add(this.btn_TrangTruoc);
            this.panel_ThongKe.Controls.Add(this.dtgv_Bill);
            this.panel_ThongKe.Controls.Add(this.btn_TrangDau);
            this.panel_ThongKe.Location = new System.Drawing.Point(12, 12);
            this.panel_ThongKe.Name = "panel_ThongKe";
            this.panel_ThongKe.Size = new System.Drawing.Size(810, 541);
            this.panel_ThongKe.TabIndex = 15;
            // 
            // button_XuatExcel
            // 
            this.button_XuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.button_XuatExcel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_XuatExcel.Location = new System.Drawing.Point(12, 477);
            this.button_XuatExcel.Name = "button_XuatExcel";
            this.button_XuatExcel.Size = new System.Drawing.Size(129, 40);
            this.button_XuatExcel.TabIndex = 34;
            this.button_XuatExcel.Text = "Excel";
            this.button_XuatExcel.UseVisualStyleBackColor = true;
            this.button_XuatExcel.Click += new System.EventHandler(this.button_XuatExcel_Click);
            // 
            // button_BieuDo
            // 
            this.button_BieuDo.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.button_BieuDo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_BieuDo.Location = new System.Drawing.Point(670, 478);
            this.button_BieuDo.Name = "button_BieuDo";
            this.button_BieuDo.Size = new System.Drawing.Size(129, 40);
            this.button_BieuDo.TabIndex = 33;
            this.button_BieuDo.Text = "Biểu đồ";
            this.button_BieuDo.UseVisualStyleBackColor = true;
            this.button_BieuDo.Click += new System.EventHandler(this.button_BieuDo_Click);
            // 
            // dtpk_ToDate
            // 
            this.dtpk_ToDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtpk_ToDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpk_ToDate.Location = new System.Drawing.Point(485, 31);
            this.dtpk_ToDate.Name = "dtpk_ToDate";
            this.dtpk_ToDate.Size = new System.Drawing.Size(314, 34);
            this.dtpk_ToDate.TabIndex = 26;
            // 
            // btn_ThongKe
            // 
            this.btn_ThongKe.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_ThongKe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ThongKe.Location = new System.Drawing.Point(336, 29);
            this.btn_ThongKe.Name = "btn_ThongKe";
            this.btn_ThongKe.Size = new System.Drawing.Size(140, 39);
            this.btn_ThongKe.TabIndex = 28;
            this.btn_ThongKe.Text = "Thống kê";
            this.btn_ThongKe.UseVisualStyleBackColor = true;
            this.btn_ThongKe.Click += new System.EventHandler(this.btn_ThongKe_Click);
            // 
            // btn_TrangCuoi
            // 
            this.btn_TrangCuoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btn_TrangCuoi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TrangCuoi.Location = new System.Drawing.Point(575, 484);
            this.btn_TrangCuoi.Name = "btn_TrangCuoi";
            this.btn_TrangCuoi.Size = new System.Drawing.Size(68, 33);
            this.btn_TrangCuoi.TabIndex = 29;
            this.btn_TrangCuoi.Text = ">>";
            this.btn_TrangCuoi.UseVisualStyleBackColor = true;
            this.btn_TrangCuoi.Click += new System.EventHandler(this.btn_TrangCuoi_Click);
            // 
            // btn_TrangKe
            // 
            this.btn_TrangKe.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btn_TrangKe.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TrangKe.Location = new System.Drawing.Point(497, 484);
            this.btn_TrangKe.Name = "btn_TrangKe";
            this.btn_TrangKe.Size = new System.Drawing.Size(72, 33);
            this.btn_TrangKe.TabIndex = 31;
            this.btn_TrangKe.Text = ">";
            this.btn_TrangKe.UseVisualStyleBackColor = true;
            this.btn_TrangKe.Click += new System.EventHandler(this.btn_TrangKe_Click);
            // 
            // dtpkFromDate
            // 
            this.dtpkFromDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtpkFromDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpkFromDate.Location = new System.Drawing.Point(12, 30);
            this.dtpkFromDate.Name = "dtpkFromDate";
            this.dtpkFromDate.Size = new System.Drawing.Size(314, 34);
            this.dtpkFromDate.TabIndex = 24;
            // 
            // txt_HienThiSoTrang
            // 
            this.txt_HienThiSoTrang.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.txt_HienThiSoTrang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_HienThiSoTrang.Location = new System.Drawing.Point(347, 484);
            this.txt_HienThiSoTrang.Name = "txt_HienThiSoTrang";
            this.txt_HienThiSoTrang.ReadOnly = true;
            this.txt_HienThiSoTrang.Size = new System.Drawing.Size(111, 34);
            this.txt_HienThiSoTrang.TabIndex = 32;
            this.txt_HienThiSoTrang.Text = "1";
            this.txt_HienThiSoTrang.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_HienThiSoTrang.TextChanged += new System.EventHandler(this.txt_HienThiSoTrang_TextChanged);
            // 
            // btn_TrangTruoc
            // 
            this.btn_TrangTruoc.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btn_TrangTruoc.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TrangTruoc.Location = new System.Drawing.Point(232, 482);
            this.btn_TrangTruoc.Name = "btn_TrangTruoc";
            this.btn_TrangTruoc.Size = new System.Drawing.Size(82, 33);
            this.btn_TrangTruoc.TabIndex = 30;
            this.btn_TrangTruoc.Text = "<";
            this.btn_TrangTruoc.UseVisualStyleBackColor = true;
            this.btn_TrangTruoc.Click += new System.EventHandler(this.btn_TrangTruoc_Click);
            // 
            // dtgv_Bill
            // 
            this.dtgv_Bill.AllowUserToAddRows = false;
            this.dtgv_Bill.AllowUserToDeleteRows = false;
            this.dtgv_Bill.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtgv_Bill.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgv_Bill.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dtgv_Bill.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(255)))), ((int)(((byte)(253)))));
            this.dtgv_Bill.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dtgv_Bill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_Bill.Location = new System.Drawing.Point(12, 74);
            this.dtgv_Bill.MultiSelect = false;
            this.dtgv_Bill.Name = "dtgv_Bill";
            this.dtgv_Bill.ReadOnly = true;
            this.dtgv_Bill.RowHeadersVisible = false;
            this.dtgv_Bill.RowHeadersWidth = 51;
            this.dtgv_Bill.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgv_Bill.Size = new System.Drawing.Size(787, 386);
            this.dtgv_Bill.TabIndex = 25;
            // 
            // btn_TrangDau
            // 
            this.btn_TrangDau.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btn_TrangDau.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TrangDau.Location = new System.Drawing.Point(144, 482);
            this.btn_TrangDau.Name = "btn_TrangDau";
            this.btn_TrangDau.Size = new System.Drawing.Size(72, 33);
            this.btn_TrangDau.TabIndex = 27;
            this.btn_TrangDau.Text = "<<";
            this.btn_TrangDau.UseVisualStyleBackColor = true;
            this.btn_TrangDau.Click += new System.EventHandler(this.btn_TrangDau_Click);
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 565);
            this.Controls.Add(this.panel_ThongKe);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thống kê đơn hàng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel_ThongKe.ResumeLayout(false);
            this.panel_ThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_Bill)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_ThongKe;
        private System.Windows.Forms.DateTimePicker dtpk_ToDate;
        private System.Windows.Forms.Button btn_ThongKe;
        private System.Windows.Forms.Button btn_TrangCuoi;
        private System.Windows.Forms.Button btn_TrangKe;
        private System.Windows.Forms.DateTimePicker dtpkFromDate;
        private System.Windows.Forms.TextBox txt_HienThiSoTrang;
        private System.Windows.Forms.Button btn_TrangTruoc;
        private System.Windows.Forms.DataGridView dtgv_Bill;
        private System.Windows.Forms.Button btn_TrangDau;
        private System.Windows.Forms.Button button_XuatExcel;
        private System.Windows.Forms.Button button_BieuDo;
    }
}