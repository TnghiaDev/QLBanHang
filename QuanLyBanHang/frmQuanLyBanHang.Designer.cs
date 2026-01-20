namespace QuanLyBanHang
{
    partial class frmQuanLyBanHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanLyBanHang));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem_QuanLyThanhVien = new System.Windows.Forms.ToolStripMenuItem();
            this.danhSachSanPhamToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loaiSanPhamtoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýNhàSảnXuấtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quảnLýNhàCungCấpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.báoCáoThốngKêToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox_BanHang = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_BanHang)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_QuanLyThanhVien,
            this.danhSachSanPhamToolStripMenuItem,
            this.loaiSanPhamtoolStripMenuItem,
            this.quảnLýNhàSảnXuấtToolStripMenuItem,
            this.quảnLýNhàCungCấpToolStripMenuItem,
            this.báoCáoThốngKêToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(13, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1376, 38);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem_QuanLyThanhVien
            // 
            this.toolStripMenuItem_QuanLyThanhVien.Name = "toolStripMenuItem_QuanLyThanhVien";
            this.toolStripMenuItem_QuanLyThanhVien.Size = new System.Drawing.Size(215, 32);
            this.toolStripMenuItem_QuanLyThanhVien.Text = "Quản Lý Thành Viên";
            this.toolStripMenuItem_QuanLyThanhVien.Click += new System.EventHandler(this.toolStripMenuItem_QuanLyThanhVien_Click);
            // 
            // danhSachSanPhamToolStripMenuItem
            // 
            this.danhSachSanPhamToolStripMenuItem.Name = "danhSachSanPhamToolStripMenuItem";
            this.danhSachSanPhamToolStripMenuItem.Size = new System.Drawing.Size(221, 32);
            this.danhSachSanPhamToolStripMenuItem.Text = "Danh sách sản phẩm";
            this.danhSachSanPhamToolStripMenuItem.Click += new System.EventHandler(this.quảnToolStripMenuItem_Click);
            // 
            // loaiSanPhamtoolStripMenuItem
            // 
            this.loaiSanPhamtoolStripMenuItem.Name = "loaiSanPhamtoolStripMenuItem";
            this.loaiSanPhamtoolStripMenuItem.Size = new System.Drawing.Size(164, 32);
            this.loaiSanPhamtoolStripMenuItem.Text = "Loại Sản Phẩm";
            this.loaiSanPhamtoolStripMenuItem.Click += new System.EventHandler(this.loaiSanPhamtoolStripMenuItem_Click);
            // 
            // quảnLýNhàSảnXuấtToolStripMenuItem
            // 
            this.quảnLýNhàSảnXuấtToolStripMenuItem.Name = "quảnLýNhàSảnXuấtToolStripMenuItem";
            this.quảnLýNhàSảnXuấtToolStripMenuItem.Size = new System.Drawing.Size(237, 32);
            this.quảnLýNhàSảnXuấtToolStripMenuItem.Text = "Quản Lý Nhà Sản Xuất";
            this.quảnLýNhàSảnXuấtToolStripMenuItem.Click += new System.EventHandler(this.quảnLýNhàSảnXuấtToolStripMenuItem_Click);
            // 
            // quảnLýNhàCungCấpToolStripMenuItem
            // 
            this.quảnLýNhàCungCấpToolStripMenuItem.Name = "quảnLýNhàCungCấpToolStripMenuItem";
            this.quảnLýNhàCungCấpToolStripMenuItem.Size = new System.Drawing.Size(242, 32);
            this.quảnLýNhàCungCấpToolStripMenuItem.Text = "Quản Lý Nhà Cung Cấp";
            this.quảnLýNhàCungCấpToolStripMenuItem.Click += new System.EventHandler(this.quảnLýNhàCungCấpToolStripMenuItem_Click);
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            this.báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            this.báoCáoThốngKêToolStripMenuItem.Size = new System.Drawing.Size(199, 32);
            this.báoCáoThốngKêToolStripMenuItem.Text = "Báo Cáo Thống Kê";
            this.báoCáoThốngKêToolStripMenuItem.Click += new System.EventHandler(this.báoCáoThốngKêToolStripMenuItem_Click);
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(81, 32);
            this.thoátToolStripMenuItem.Text = "Thoát";
            this.thoátToolStripMenuItem.Click += new System.EventHandler(this.thoátToolStripMenuItem_Click);
            // 
            // pictureBox_BanHang
            // 
            this.pictureBox_BanHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_BanHang.Image = global::QuanLyBanHang.Properties.Resources.quanlymeo;
            this.pictureBox_BanHang.Location = new System.Drawing.Point(12, 48);
            this.pictureBox_BanHang.Name = "pictureBox_BanHang";
            this.pictureBox_BanHang.Size = new System.Drawing.Size(1352, 643);
            this.pictureBox_BanHang.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_BanHang.TabIndex = 1;
            this.pictureBox_BanHang.TabStop = false;
            // 
            // frmQuanLyBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1376, 703);
            this.Controls.Add(this.pictureBox_BanHang);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmQuanLyBanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Kho ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmQuanLyBanHang_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_BanHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem danhSachSanPhamToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýNhàCungCấpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quảnLýNhàSảnXuấtToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox_BanHang;
        private System.Windows.Forms.ToolStripMenuItem loaiSanPhamtoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_QuanLyThanhVien;
    }
}