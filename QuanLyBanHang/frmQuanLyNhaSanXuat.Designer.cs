namespace QuanLyBanHang
{
    partial class frmQuanLyNhaSanXuat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanLyNhaSanXuat));
            this.textBox_ThongTin = new System.Windows.Forms.TextBox();
            this.textBox_TenNSX = new System.Windows.Forms.TextBox();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.textBox_MaNSX = new System.Windows.Forms.TextBox();
            this.label_ThongTin = new System.Windows.Forms.Label();
            this.label_TenNSX = new System.Windows.Forms.Label();
            this.label_MaNSX = new System.Windows.Forms.Label();
            this.dataGridView_NhaSanXuat = new System.Windows.Forms.DataGridView();
            this.panel_NhaSanXuat = new System.Windows.Forms.Panel();
            this.button_TimKiem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_NhaSanXuat)).BeginInit();
            this.panel_NhaSanXuat.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox_ThongTin
            // 
            this.textBox_ThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_ThongTin.Enabled = false;
            this.textBox_ThongTin.Location = new System.Drawing.Point(984, 70);
            this.textBox_ThongTin.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_ThongTin.Name = "textBox_ThongTin";
            this.textBox_ThongTin.Size = new System.Drawing.Size(236, 30);
            this.textBox_ThongTin.TabIndex = 38;
            // 
            // textBox_TenNSX
            // 
            this.textBox_TenNSX.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_TenNSX.Enabled = false;
            this.textBox_TenNSX.Location = new System.Drawing.Point(585, 70);
            this.textBox_TenNSX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_TenNSX.Name = "textBox_TenNSX";
            this.textBox_TenNSX.Size = new System.Drawing.Size(250, 30);
            this.textBox_TenNSX.TabIndex = 37;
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
            // textBox_MaNSX
            // 
            this.textBox_MaNSX.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox_MaNSX.Enabled = false;
            this.textBox_MaNSX.Location = new System.Drawing.Point(172, 68);
            this.textBox_MaNSX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox_MaNSX.Name = "textBox_MaNSX";
            this.textBox_MaNSX.Size = new System.Drawing.Size(250, 30);
            this.textBox_MaNSX.TabIndex = 25;
            // 
            // label_ThongTin
            // 
            this.label_ThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_ThongTin.AutoSize = true;
            this.label_ThongTin.Location = new System.Drawing.Point(873, 71);
            this.label_ThongTin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_ThongTin.Name = "label_ThongTin";
            this.label_ThongTin.Size = new System.Drawing.Size(103, 25);
            this.label_ThongTin.TabIndex = 23;
            this.label_ThongTin.Text = "Thông tin";
            // 
            // label_TenNSX
            // 
            this.label_TenNSX.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_TenNSX.AutoSize = true;
            this.label_TenNSX.Location = new System.Drawing.Point(460, 73);
            this.label_TenNSX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_TenNSX.Name = "label_TenNSX";
            this.label_TenNSX.Size = new System.Drawing.Size(101, 25);
            this.label_TenNSX.TabIndex = 21;
            this.label_TenNSX.Text = "Tên NSX";
            // 
            // label_MaNSX
            // 
            this.label_MaNSX.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label_MaNSX.AutoSize = true;
            this.label_MaNSX.Location = new System.Drawing.Point(57, 71);
            this.label_MaNSX.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_MaNSX.Name = "label_MaNSX";
            this.label_MaNSX.Size = new System.Drawing.Size(93, 25);
            this.label_MaNSX.TabIndex = 19;
            this.label_MaNSX.Text = "Mã NSX";
            // 
            // dataGridView_NhaSanXuat
            // 
            this.dataGridView_NhaSanXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView_NhaSanXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_NhaSanXuat.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView_NhaSanXuat.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView_NhaSanXuat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView_NhaSanXuat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_NhaSanXuat.Location = new System.Drawing.Point(7, 294);
            this.dataGridView_NhaSanXuat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView_NhaSanXuat.Name = "dataGridView_NhaSanXuat";
            this.dataGridView_NhaSanXuat.ReadOnly = true;
            this.dataGridView_NhaSanXuat.RowHeadersWidth = 51;
            this.dataGridView_NhaSanXuat.RowTemplate.Height = 24;
            this.dataGridView_NhaSanXuat.Size = new System.Drawing.Size(1241, 399);
            this.dataGridView_NhaSanXuat.TabIndex = 18;
            this.dataGridView_NhaSanXuat.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_NhaSanXuat_CellClick);
            // 
            // panel_NhaSanXuat
            // 
            this.panel_NhaSanXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_NhaSanXuat.Controls.Add(this.button_TimKiem);
            this.panel_NhaSanXuat.Controls.Add(this.textBox_ThongTin);
            this.panel_NhaSanXuat.Controls.Add(this.textBox_TenNSX);
            this.panel_NhaSanXuat.Controls.Add(this.btnThoat);
            this.panel_NhaSanXuat.Controls.Add(this.btnLuu);
            this.panel_NhaSanXuat.Controls.Add(this.btnXoa);
            this.panel_NhaSanXuat.Controls.Add(this.btnSua);
            this.panel_NhaSanXuat.Controls.Add(this.btnThem);
            this.panel_NhaSanXuat.Controls.Add(this.textBox_MaNSX);
            this.panel_NhaSanXuat.Controls.Add(this.label_ThongTin);
            this.panel_NhaSanXuat.Controls.Add(this.label_TenNSX);
            this.panel_NhaSanXuat.Controls.Add(this.label_MaNSX);
            this.panel_NhaSanXuat.Controls.Add(this.dataGridView_NhaSanXuat);
            this.panel_NhaSanXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel_NhaSanXuat.Location = new System.Drawing.Point(12, 12);
            this.panel_NhaSanXuat.Name = "panel_NhaSanXuat";
            this.panel_NhaSanXuat.Size = new System.Drawing.Size(1256, 709);
            this.panel_NhaSanXuat.TabIndex = 3;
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
            // frmQuanLyNhaSanXuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 733);
            this.Controls.Add(this.panel_NhaSanXuat);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmQuanLyNhaSanXuat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý nhà sản xuất";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_NhaSanXuat)).EndInit();
            this.panel_NhaSanXuat.ResumeLayout(false);
            this.panel_NhaSanXuat.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox textBox_ThongTin;
        private System.Windows.Forms.TextBox textBox_TenNSX;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox textBox_MaNSX;
        private System.Windows.Forms.Label label_ThongTin;
        private System.Windows.Forms.Label label_TenNSX;
        private System.Windows.Forms.Label label_MaNSX;
        private System.Windows.Forms.DataGridView dataGridView_NhaSanXuat;
        private System.Windows.Forms.Panel panel_NhaSanXuat;
        private System.Windows.Forms.Button button_TimKiem;
    }
}