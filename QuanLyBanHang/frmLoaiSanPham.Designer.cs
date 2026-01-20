namespace QuanLyBanHang
{
    partial class frmLoaiSanPham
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLoaiSanPham));
            this.panel_NhaSanXuat = new System.Windows.Forms.Panel();
            this.button_TimKiem = new System.Windows.Forms.Button();
            this.textBox_Icon = new System.Windows.Forms.TextBox();
            this.textBox_TenLoai = new System.Windows.Forms.TextBox();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.textBox_MaLoaiSP = new System.Windows.Forms.TextBox();
            this.label_Icon = new System.Windows.Forms.Label();
            this.label_TenLoai = new System.Windows.Forms.Label();
            this.label_MaLoaiSP = new System.Windows.Forms.Label();
            this.dataGridView_LoaiSanPham = new System.Windows.Forms.DataGridView();
            this.textBox_BiDanh = new System.Windows.Forms.TextBox();
            this.label_BiDanh = new System.Windows.Forms.Label();
            this.panel_NhaSanXuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_LoaiSanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_NhaSanXuat
            // 
            this.panel_NhaSanXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_NhaSanXuat.Controls.Add(this.textBox_BiDanh);
            this.panel_NhaSanXuat.Controls.Add(this.label_BiDanh);
            this.panel_NhaSanXuat.Controls.Add(this.button_TimKiem);
            this.panel_NhaSanXuat.Controls.Add(this.textBox_Icon);
            this.panel_NhaSanXuat.Controls.Add(this.textBox_TenLoai);
            this.panel_NhaSanXuat.Controls.Add(this.btnThoat);
            this.panel_NhaSanXuat.Controls.Add(this.btnLuu);
            this.panel_NhaSanXuat.Controls.Add(this.btnXoa);
            this.panel_NhaSanXuat.Controls.Add(this.btnSua);
            this.panel_NhaSanXuat.Controls.Add(this.btnThem);
            this.panel_NhaSanXuat.Controls.Add(this.textBox_MaLoaiSP);
            this.panel_NhaSanXuat.Controls.Add(this.label_Icon);
            this.panel_NhaSanXuat.Controls.Add(this.label_TenLoai);
            this.panel_NhaSanXuat.Controls.Add(this.label_MaLoaiSP);
            this.panel_NhaSanXuat.Controls.Add(this.dataGridView_LoaiSanPham);
            this.panel_NhaSanXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel_NhaSanXuat.Location = new System.Drawing.Point(12, 12);
            this.panel_NhaSanXuat.Name = "panel_NhaSanXuat";
            this.panel_NhaSanXuat.Size = new System.Drawing.Size(1256, 709);
            this.panel_NhaSanXuat.TabIndex = 4;
            // 
            // button_TimKiem
            // 
            this.button_TimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button_TimKiem.Enabled = false;
            this.button_TimKiem.Location = new System.Drawing.Point(844, 190);
            this.button_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button_TimKiem.Name = "button_TimKiem";
            this.button_TimKiem.Size = new System.Drawing.Size(155, 72);
            this.button_TimKiem.TabIndex = 39;
            this.button_TimKiem.Text = "Tìm kiếm";
            this.button_TimKiem.UseVisualStyleBackColor = true;
            this.button_TimKiem.Click += new System.EventHandler(this.button_TimKiem_Click);
            // 
            // textBox_Icon
            // 
            this.textBox_Icon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_Icon.Enabled = false;
            this.textBox_Icon.Location = new System.Drawing.Point(984, 70);
            this.textBox_Icon.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_Icon.Name = "textBox_Icon";
            this.textBox_Icon.Size = new System.Drawing.Size(236, 30);
            this.textBox_Icon.TabIndex = 38;
            // 
            // textBox_TenLoai
            // 
            this.textBox_TenLoai.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_TenLoai.Enabled = false;
            this.textBox_TenLoai.Location = new System.Drawing.Point(585, 70);
            this.textBox_TenLoai.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_TenLoai.Name = "textBox_TenLoai";
            this.textBox_TenLoai.Size = new System.Drawing.Size(250, 30);
            this.textBox_TenLoai.TabIndex = 37;
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThoat.Location = new System.Drawing.Point(1026, 190);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(172, 73);
            this.btnThoat.TabIndex = 35;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLuu.Enabled = false;
            this.btnLuu.Location = new System.Drawing.Point(663, 190);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(155, 72);
            this.btnLuu.TabIndex = 34;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnXoa.Enabled = false;
            this.btnXoa.Location = new System.Drawing.Point(469, 190);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(155, 72);
            this.btnXoa.TabIndex = 33;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSua.Enabled = false;
            this.btnSua.Location = new System.Drawing.Point(273, 190);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(155, 72);
            this.btnSua.TabIndex = 32;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThem.Location = new System.Drawing.Point(74, 190);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(155, 72);
            this.btnThem.TabIndex = 31;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // textBox_MaLoaiSP
            // 
            this.textBox_MaLoaiSP.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_MaLoaiSP.Enabled = false;
            this.textBox_MaLoaiSP.Location = new System.Drawing.Point(172, 68);
            this.textBox_MaLoaiSP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_MaLoaiSP.Name = "textBox_MaLoaiSP";
            this.textBox_MaLoaiSP.Size = new System.Drawing.Size(250, 30);
            this.textBox_MaLoaiSP.TabIndex = 25;
            // 
            // label_Icon
            // 
            this.label_Icon.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_Icon.AutoSize = true;
            this.label_Icon.Location = new System.Drawing.Point(899, 73);
            this.label_Icon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_Icon.Name = "label_Icon";
            this.label_Icon.Size = new System.Drawing.Size(53, 25);
            this.label_Icon.TabIndex = 23;
            this.label_Icon.Text = "Icon";
            // 
            // label_TenLoai
            // 
            this.label_TenLoai.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_TenLoai.AutoSize = true;
            this.label_TenLoai.Location = new System.Drawing.Point(460, 73);
            this.label_TenLoai.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_TenLoai.Name = "label_TenLoai";
            this.label_TenLoai.Size = new System.Drawing.Size(90, 25);
            this.label_TenLoai.TabIndex = 21;
            this.label_TenLoai.Text = "Tên loại";
            // 
            // label_MaLoaiSP
            // 
            this.label_MaLoaiSP.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_MaLoaiSP.AutoSize = true;
            this.label_MaLoaiSP.Location = new System.Drawing.Point(47, 73);
            this.label_MaLoaiSP.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MaLoaiSP.Name = "label_MaLoaiSP";
            this.label_MaLoaiSP.Size = new System.Drawing.Size(117, 25);
            this.label_MaLoaiSP.TabIndex = 19;
            this.label_MaLoaiSP.Text = "Mã loại SP";
            // 
            // dataGridView_LoaiSanPham
            // 
            this.dataGridView_LoaiSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView_LoaiSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_LoaiSanPham.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView_LoaiSanPham.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView_LoaiSanPham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_LoaiSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_LoaiSanPham.Location = new System.Drawing.Point(7, 294);
            this.dataGridView_LoaiSanPham.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView_LoaiSanPham.Name = "dataGridView_LoaiSanPham";
            this.dataGridView_LoaiSanPham.ReadOnly = true;
            this.dataGridView_LoaiSanPham.RowHeadersWidth = 51;
            this.dataGridView_LoaiSanPham.RowTemplate.Height = 24;
            this.dataGridView_LoaiSanPham.Size = new System.Drawing.Size(1241, 399);
            this.dataGridView_LoaiSanPham.TabIndex = 18;
            this.dataGridView_LoaiSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_LoaiSanPham_CellClick);
            // 
            // textBox_BiDanh
            // 
            this.textBox_BiDanh.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_BiDanh.Enabled = false;
            this.textBox_BiDanh.Location = new System.Drawing.Point(585, 133);
            this.textBox_BiDanh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_BiDanh.Name = "textBox_BiDanh";
            this.textBox_BiDanh.Size = new System.Drawing.Size(250, 30);
            this.textBox_BiDanh.TabIndex = 41;
            // 
            // label_BiDanh
            // 
            this.label_BiDanh.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_BiDanh.AutoSize = true;
            this.label_BiDanh.Location = new System.Drawing.Point(465, 138);
            this.label_BiDanh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_BiDanh.Name = "label_BiDanh";
            this.label_BiDanh.Size = new System.Drawing.Size(85, 25);
            this.label_BiDanh.TabIndex = 40;
            this.label_BiDanh.Text = "Bí danh";
            // 
            // frmLoaiSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 733);
            this.Controls.Add(this.panel_NhaSanXuat);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frmLoaiSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý loại sản phẩm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel_NhaSanXuat.ResumeLayout(false);
            this.panel_NhaSanXuat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_LoaiSanPham)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_NhaSanXuat;
        private System.Windows.Forms.Button button_TimKiem;
        private System.Windows.Forms.TextBox textBox_Icon;
        private System.Windows.Forms.TextBox textBox_TenLoai;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox textBox_MaLoaiSP;
        private System.Windows.Forms.Label label_Icon;
        private System.Windows.Forms.Label label_TenLoai;
        private System.Windows.Forms.Label label_MaLoaiSP;
        private System.Windows.Forms.DataGridView dataGridView_LoaiSanPham;
        private System.Windows.Forms.TextBox textBox_BiDanh;
        private System.Windows.Forms.Label label_BiDanh;
    }
}