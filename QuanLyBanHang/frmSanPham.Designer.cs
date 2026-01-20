namespace QuanLyBanHang
{
    partial class frmSanPham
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSanPham));
            this.panel_SanPham = new System.Windows.Forms.Panel();
            this.button_TimKiem = new System.Windows.Forms.Button();
            this.numericUpDown_GiaBan = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_SoLuong = new System.Windows.Forms.NumericUpDown();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.cboNSX = new System.Windows.Forms.ComboBox();
            this.cboLoaiSP = new System.Windows.Forms.ComboBox();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView_SanPham = new System.Windows.Forms.DataGridView();
            this.button_BieuDo = new System.Windows.Forms.Button();
            this.panel_SanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_GiaBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_SoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_SanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_SanPham
            // 
            this.panel_SanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_SanPham.Controls.Add(this.button_BieuDo);
            this.panel_SanPham.Controls.Add(this.button_TimKiem);
            this.panel_SanPham.Controls.Add(this.numericUpDown_GiaBan);
            this.panel_SanPham.Controls.Add(this.numericUpDown_SoLuong);
            this.panel_SanPham.Controls.Add(this.btnThoat);
            this.panel_SanPham.Controls.Add(this.btnLuu);
            this.panel_SanPham.Controls.Add(this.btnXoa);
            this.panel_SanPham.Controls.Add(this.btnSua);
            this.panel_SanPham.Controls.Add(this.btnThem);
            this.panel_SanPham.Controls.Add(this.cboNSX);
            this.panel_SanPham.Controls.Add(this.cboLoaiSP);
            this.panel_SanPham.Controls.Add(this.txtTenSP);
            this.panel_SanPham.Controls.Add(this.label6);
            this.panel_SanPham.Controls.Add(this.label5);
            this.panel_SanPham.Controls.Add(this.label4);
            this.panel_SanPham.Controls.Add(this.label3);
            this.panel_SanPham.Controls.Add(this.label1);
            this.panel_SanPham.Controls.Add(this.dataGridView_SanPham);
            this.panel_SanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel_SanPham.Location = new System.Drawing.Point(12, 12);
            this.panel_SanPham.Name = "panel_SanPham";
            this.panel_SanPham.Size = new System.Drawing.Size(1208, 683);
            this.panel_SanPham.TabIndex = 1;
            // 
            // button_TimKiem
            // 
            this.button_TimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button_TimKiem.Enabled = false;
            this.button_TimKiem.Location = new System.Drawing.Point(829, 183);
            this.button_TimKiem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button_TimKiem.Name = "button_TimKiem";
            this.button_TimKiem.Size = new System.Drawing.Size(155, 72);
            this.button_TimKiem.TabIndex = 38;
            this.button_TimKiem.Text = "Tìm kiếm";
            this.button_TimKiem.UseVisualStyleBackColor = true;
            this.button_TimKiem.Click += new System.EventHandler(this.button_TimKiem_Click);
            // 
            // numericUpDown_GiaBan
            // 
            this.numericUpDown_GiaBan.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.numericUpDown_GiaBan.Enabled = false;
            this.numericUpDown_GiaBan.Location = new System.Drawing.Point(587, 16);
            this.numericUpDown_GiaBan.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.numericUpDown_GiaBan.Name = "numericUpDown_GiaBan";
            this.numericUpDown_GiaBan.Size = new System.Drawing.Size(235, 30);
            this.numericUpDown_GiaBan.TabIndex = 37;
            // 
            // numericUpDown_SoLuong
            // 
            this.numericUpDown_SoLuong.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.numericUpDown_SoLuong.Enabled = false;
            this.numericUpDown_SoLuong.Location = new System.Drawing.Point(331, 107);
            this.numericUpDown_SoLuong.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.numericUpDown_SoLuong.Name = "numericUpDown_SoLuong";
            this.numericUpDown_SoLuong.Size = new System.Drawing.Size(235, 30);
            this.numericUpDown_SoLuong.TabIndex = 36;
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnThoat.Location = new System.Drawing.Point(1028, 183);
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
            this.btnLuu.Location = new System.Drawing.Point(623, 184);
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
            this.btnXoa.Location = new System.Drawing.Point(429, 184);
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
            this.btnSua.Location = new System.Drawing.Point(233, 184);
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
            this.btnThem.Location = new System.Drawing.Point(34, 184);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(155, 72);
            this.btnThem.TabIndex = 31;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // cboNSX
            // 
            this.cboNSX.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cboNSX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNSX.Enabled = false;
            this.cboNSX.FormattingEnabled = true;
            this.cboNSX.Location = new System.Drawing.Point(714, 104);
            this.cboNSX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboNSX.Name = "cboNSX";
            this.cboNSX.Size = new System.Drawing.Size(195, 33);
            this.cboNSX.TabIndex = 30;
            // 
            // cboLoaiSP
            // 
            this.cboLoaiSP.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cboLoaiSP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiSP.Enabled = false;
            this.cboLoaiSP.FormattingEnabled = true;
            this.cboLoaiSP.Location = new System.Drawing.Point(970, 13);
            this.cboLoaiSP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboLoaiSP.Name = "cboLoaiSP";
            this.cboLoaiSP.Size = new System.Drawing.Size(195, 33);
            this.cboLoaiSP.TabIndex = 29;
            // 
            // txtTenSP
            // 
            this.txtTenSP.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtTenSP.Enabled = false;
            this.txtTenSP.Location = new System.Drawing.Point(156, 16);
            this.txtTenSP.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.Size = new System.Drawing.Size(273, 30);
            this.txtTenSP.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(618, 109);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 25);
            this.label6.TabIndex = 24;
            this.label6.Text = "NSX";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(865, 21);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 25);
            this.label5.TabIndex = 23;
            this.label5.Text = "Loại";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(193, 107);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 25);
            this.label4.TabIndex = 22;
            this.label4.Text = "Số Lượng";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(473, 19);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 25);
            this.label3.TabIndex = 21;
            this.label3.Text = "Giá Bán";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 25);
            this.label1.TabIndex = 19;
            this.label1.Text = "Tên";
            // 
            // dataGridView_SanPham
            // 
            this.dataGridView_SanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView_SanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_SanPham.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView_SanPham.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView_SanPham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_SanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_SanPham.Location = new System.Drawing.Point(7, 294);
            this.dataGridView_SanPham.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView_SanPham.Name = "dataGridView_SanPham";
            this.dataGridView_SanPham.ReadOnly = true;
            this.dataGridView_SanPham.RowHeadersWidth = 51;
            this.dataGridView_SanPham.RowTemplate.Height = 24;
            this.dataGridView_SanPham.Size = new System.Drawing.Size(1193, 373);
            this.dataGridView_SanPham.TabIndex = 18;
            this.dataGridView_SanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_SanPham_CellClick);
            // 
            // button_BieuDo
            // 
            this.button_BieuDo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button_BieuDo.Location = new System.Drawing.Point(1007, 85);
            this.button_BieuDo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button_BieuDo.Name = "button_BieuDo";
            this.button_BieuDo.Size = new System.Drawing.Size(172, 73);
            this.button_BieuDo.TabIndex = 39;
            this.button_BieuDo.Text = "Biểu đồ";
            this.button_BieuDo.UseVisualStyleBackColor = true;
            this.button_BieuDo.Click += new System.EventHandler(this.button_BieuDo_Click);
            // 
            // frmSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1232, 675);
            this.Controls.Add(this.panel_SanPham);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh sách sàn phẩm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel_SanPham.ResumeLayout(false);
            this.panel_SanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_GiaBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_SoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_SanPham)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_SanPham;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cboNSX;
        private System.Windows.Forms.ComboBox cboLoaiSP;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView_SanPham;
        private System.Windows.Forms.NumericUpDown numericUpDown_SoLuong;
        private System.Windows.Forms.NumericUpDown numericUpDown_GiaBan;
        private System.Windows.Forms.Button button_TimKiem;
        private System.Windows.Forms.Button button_BieuDo;
    }
}