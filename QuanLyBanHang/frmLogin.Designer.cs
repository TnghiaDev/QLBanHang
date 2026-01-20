namespace QuanLyBanHang
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.panel_Login = new System.Windows.Forms.Panel();
            this.button_DangNhap = new System.Windows.Forms.Button();
            this.label_MatKhau = new System.Windows.Forms.Label();
            this.label_NguoiDung = new System.Windows.Forms.Label();
            this.checkBox_HienThiMatKhau = new System.Windows.Forms.CheckBox();
            this.button_NhapLai = new System.Windows.Forms.Button();
            this.label_DangNhap = new System.Windows.Forms.Label();
            this.pictureBox_LogoNTTU = new System.Windows.Forms.PictureBox();
            this.textBox_NguoiDung = new System.Windows.Forms.TextBox();
            this.textBox_MatKhau = new System.Windows.Forms.TextBox();
            this.panel_Login.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_LogoNTTU)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Login
            // 
            this.panel_Login.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_Login.Controls.Add(this.textBox_MatKhau);
            this.panel_Login.Controls.Add(this.textBox_NguoiDung);
            this.panel_Login.Controls.Add(this.pictureBox_LogoNTTU);
            this.panel_Login.Controls.Add(this.label_DangNhap);
            this.panel_Login.Controls.Add(this.button_NhapLai);
            this.panel_Login.Controls.Add(this.checkBox_HienThiMatKhau);
            this.panel_Login.Controls.Add(this.button_DangNhap);
            this.panel_Login.Controls.Add(this.label_MatKhau);
            this.panel_Login.Controls.Add(this.label_NguoiDung);
            this.panel_Login.Location = new System.Drawing.Point(12, 12);
            this.panel_Login.Name = "panel_Login";
            this.panel_Login.Size = new System.Drawing.Size(763, 388);
            this.panel_Login.TabIndex = 3;
            // 
            // button_DangNhap
            // 
            this.button_DangNhap.Location = new System.Drawing.Point(148, 330);
            this.button_DangNhap.Margin = new System.Windows.Forms.Padding(5);
            this.button_DangNhap.Name = "button_DangNhap";
            this.button_DangNhap.Size = new System.Drawing.Size(133, 36);
            this.button_DangNhap.TabIndex = 5;
            this.button_DangNhap.Text = "Đăng nhập";
            this.button_DangNhap.UseVisualStyleBackColor = true;
            this.button_DangNhap.Click += new System.EventHandler(this.button_DangNhap_Click);
            // 
            // label_MatKhau
            // 
            this.label_MatKhau.AutoSize = true;
            this.label_MatKhau.Location = new System.Drawing.Point(103, 210);
            this.label_MatKhau.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label_MatKhau.Name = "label_MatKhau";
            this.label_MatKhau.Size = new System.Drawing.Size(105, 25);
            this.label_MatKhau.TabIndex = 4;
            this.label_MatKhau.Text = "Mật Khẩu";
            // 
            // label_NguoiDung
            // 
            this.label_NguoiDung.AutoSize = true;
            this.label_NguoiDung.Location = new System.Drawing.Point(103, 124);
            this.label_NguoiDung.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label_NguoiDung.Name = "label_NguoiDung";
            this.label_NguoiDung.Size = new System.Drawing.Size(125, 25);
            this.label_NguoiDung.TabIndex = 3;
            this.label_NguoiDung.Text = "Người Dùng";
            // 
            // checkBox_HienThiMatKhau
            // 
            this.checkBox_HienThiMatKhau.AutoSize = true;
            this.checkBox_HienThiMatKhau.Location = new System.Drawing.Point(321, 269);
            this.checkBox_HienThiMatKhau.Name = "checkBox_HienThiMatKhau";
            this.checkBox_HienThiMatKhau.Size = new System.Drawing.Size(201, 29);
            this.checkBox_HienThiMatKhau.TabIndex = 8;
            this.checkBox_HienThiMatKhau.Text = "Hiển thị mật khẩu";
            this.checkBox_HienThiMatKhau.UseVisualStyleBackColor = true;
            this.checkBox_HienThiMatKhau.CheckedChanged += new System.EventHandler(this.checkBox_HienThiMatKhau_CheckedChanged);
            // 
            // button_NhapLai
            // 
            this.button_NhapLai.Location = new System.Drawing.Point(491, 330);
            this.button_NhapLai.Margin = new System.Windows.Forms.Padding(5);
            this.button_NhapLai.Name = "button_NhapLai";
            this.button_NhapLai.Size = new System.Drawing.Size(122, 36);
            this.button_NhapLai.TabIndex = 9;
            this.button_NhapLai.Text = "Nhập lại";
            this.button_NhapLai.UseVisualStyleBackColor = true;
            this.button_NhapLai.Click += new System.EventHandler(this.button_NhapLai_Click);
            // 
            // label_DangNhap
            // 
            this.label_DangNhap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label_DangNhap.AutoSize = true;
            this.label_DangNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_DangNhap.Location = new System.Drawing.Point(329, 34);
            this.label_DangNhap.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label_DangNhap.Name = "label_DangNhap";
            this.label_DangNhap.Size = new System.Drawing.Size(203, 36);
            this.label_DangNhap.TabIndex = 10;
            this.label_DangNhap.Text = "ĐĂNG NHẬP";
            // 
            // pictureBox_LogoNTTU
            // 
            this.pictureBox_LogoNTTU.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox_LogoNTTU.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox_LogoNTTU.Image")));
            this.pictureBox_LogoNTTU.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox_LogoNTTU.InitialImage")));
            this.pictureBox_LogoNTTU.Location = new System.Drawing.Point(219, 9);
            this.pictureBox_LogoNTTU.Name = "pictureBox_LogoNTTU";
            this.pictureBox_LogoNTTU.Size = new System.Drawing.Size(92, 90);
            this.pictureBox_LogoNTTU.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox_LogoNTTU.TabIndex = 11;
            this.pictureBox_LogoNTTU.TabStop = false;
            // 
            // textBox_NguoiDung
            // 
            this.textBox_NguoiDung.Location = new System.Drawing.Point(321, 124);
            this.textBox_NguoiDung.Name = "textBox_NguoiDung";
            this.textBox_NguoiDung.Size = new System.Drawing.Size(292, 30);
            this.textBox_NguoiDung.TabIndex = 12;
            this.textBox_NguoiDung.Text = "Admin";
            // 
            // textBox_MatKhau
            // 
            this.textBox_MatKhau.Location = new System.Drawing.Point(321, 205);
            this.textBox_MatKhau.Name = "textBox_MatKhau";
            this.textBox_MatKhau.Size = new System.Drawing.Size(292, 30);
            this.textBox_MatKhau.TabIndex = 13;
            this.textBox_MatKhau.Text = "123456";
            // 
            // frmLogin
            // 
            this.AcceptButton = this.button_DangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(787, 412);
            this.Controls.Add(this.panel_Login);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng Nhập";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmLogin_FormClosing);
            this.panel_Login.ResumeLayout(false);
            this.panel_Login.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox_LogoNTTU)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Login;
        private System.Windows.Forms.Button button_DangNhap;
        private System.Windows.Forms.Label label_MatKhau;
        private System.Windows.Forms.Label label_NguoiDung;
        private System.Windows.Forms.Label label_DangNhap;
        private System.Windows.Forms.Button button_NhapLai;
        private System.Windows.Forms.CheckBox checkBox_HienThiMatKhau;
        private System.Windows.Forms.PictureBox pictureBox_LogoNTTU;
        private System.Windows.Forms.TextBox textBox_MatKhau;
        private System.Windows.Forms.TextBox textBox_NguoiDung;
    }
}