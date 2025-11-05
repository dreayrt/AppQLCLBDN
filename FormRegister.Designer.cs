namespace QL_CLB_DN
{
    partial class FormRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtMaSV = new TextBox();
            lblErrorMaSv = new Label();
            lblErrorHoTen = new Label();
            txtHoTen = new TextBox();
            lblErrorLop = new Label();
            txtLop = new TextBox();
            lblErrorEmail = new Label();
            txtEmail = new TextBox();
            lblErrorSDT = new Label();
            txtSDT = new TextBox();
            lblErrorMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblErrorTenDangNhap = new Label();
            txtUserName = new TextBox();
            lblErrorNgaySinh = new Label();
            btnHuy = new Button();
            btnDangKy = new Button();
            dateTimePicker1 = new DateTimePicker();
            lblErrorXacNhanMK = new Label();
            txtXacNhanMK = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(303, 78);
            label1.Name = "label1";
            label1.Size = new Size(414, 62);
            label1.TabIndex = 0;
            label1.Text = "Đăng Ký Tài Khoản";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(103, 226);
            txtMaSV.Margin = new Padding(3, 4, 3, 4);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.PlaceholderText = "Mã sinh viên";
            txtMaSV.Size = new Size(148, 27);
            txtMaSV.TabIndex = 1;
            txtMaSV.TextChanged += txtMaSV_TextChanged;
            // 
            // lblErrorMaSv
            // 
            lblErrorMaSv.AutoSize = true;
            lblErrorMaSv.Location = new Point(103, 186);
            lblErrorMaSv.Name = "lblErrorMaSv";
            lblErrorMaSv.Size = new Size(50, 20);
            lblErrorMaSv.TabIndex = 2;
            lblErrorMaSv.Text = "label2";
            // 
            // lblErrorHoTen
            // 
            lblErrorHoTen.AutoSize = true;
            lblErrorHoTen.Location = new Point(103, 286);
            lblErrorHoTen.Name = "lblErrorHoTen";
            lblErrorHoTen.Size = new Size(50, 20);
            lblErrorHoTen.TabIndex = 4;
            lblErrorHoTen.Text = "label3";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(103, 326);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.PlaceholderText = "Họ tên sinh viên";
            txtHoTen.Size = new Size(148, 27);
            txtHoTen.TabIndex = 3;
            txtHoTen.Leave += txtHoTen_Leave;
            // 
            // lblErrorLop
            // 
            lblErrorLop.AutoSize = true;
            lblErrorLop.Location = new Point(103, 392);
            lblErrorLop.Name = "lblErrorLop";
            lblErrorLop.Size = new Size(50, 20);
            lblErrorLop.TabIndex = 6;
            lblErrorLop.Text = "label4";
            // 
            // txtLop
            // 
            txtLop.Location = new Point(103, 432);
            txtLop.Margin = new Padding(3, 4, 3, 4);
            txtLop.Name = "txtLop";
            txtLop.PlaceholderText = "Lớp";
            txtLop.Size = new Size(148, 27);
            txtLop.TabIndex = 5;
            txtLop.TextChanged += txtLop_TextChanged;
            // 
            // lblErrorEmail
            // 
            lblErrorEmail.AutoSize = true;
            lblErrorEmail.Location = new Point(389, 186);
            lblErrorEmail.Name = "lblErrorEmail";
            lblErrorEmail.Size = new Size(50, 20);
            lblErrorEmail.TabIndex = 8;
            lblErrorEmail.Text = "label5";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(389, 226);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(157, 27);
            txtEmail.TabIndex = 7;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // lblErrorSDT
            // 
            lblErrorSDT.AutoSize = true;
            lblErrorSDT.Location = new Point(389, 286);
            lblErrorSDT.Name = "lblErrorSDT";
            lblErrorSDT.Size = new Size(50, 20);
            lblErrorSDT.TabIndex = 10;
            lblErrorSDT.Text = "label6";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(389, 326);
            txtSDT.Margin = new Padding(3, 4, 3, 4);
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "Số điện thoại";
            txtSDT.Size = new Size(157, 27);
            txtSDT.TabIndex = 9;
            txtSDT.TextChanged += txtSDT_TextChanged;
            // 
            // lblErrorMatKhau
            // 
            lblErrorMatKhau.AutoSize = true;
            lblErrorMatKhau.Location = new Point(707, 274);
            lblErrorMatKhau.Name = "lblErrorMatKhau";
            lblErrorMatKhau.Size = new Size(50, 20);
            lblErrorMatKhau.TabIndex = 12;
            lblErrorMatKhau.Text = "label7";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(707, 314);
            txtMatKhau.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.PlaceholderText = "Mật Khẩu";
            txtMatKhau.Size = new Size(157, 27);
            txtMatKhau.TabIndex = 11;
            txtMatKhau.TextChanged += txtMatKhau_TextChanged;
            // 
            // lblErrorTenDangNhap
            // 
            lblErrorTenDangNhap.AutoSize = true;
            lblErrorTenDangNhap.Location = new Point(707, 186);
            lblErrorTenDangNhap.Name = "lblErrorTenDangNhap";
            lblErrorTenDangNhap.Size = new Size(50, 20);
            lblErrorTenDangNhap.TabIndex = 14;
            lblErrorTenDangNhap.Text = "label8";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(707, 226);
            txtUserName.Margin = new Padding(3, 4, 3, 4);
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "Tên đăng nhập";
            txtUserName.Size = new Size(156, 27);
            txtUserName.TabIndex = 13;
            txtUserName.TextChanged += txtUserName_TextChanged;
            // 
            // lblErrorNgaySinh
            // 
            lblErrorNgaySinh.AutoSize = true;
            lblErrorNgaySinh.Location = new Point(389, 392);
            lblErrorNgaySinh.Name = "lblErrorNgaySinh";
            lblErrorNgaySinh.Size = new Size(50, 20);
            lblErrorNgaySinh.TabIndex = 16;
            lblErrorNgaySinh.Text = "label9";
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(341, 543);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(86, 31);
            btnHuy.TabIndex = 17;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnDangKy
            // 
            btnDangKy.Location = new Point(574, 543);
            btnDangKy.Margin = new Padding(3, 4, 3, 4);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(86, 31);
            btnDangKy.TabIndex = 18;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = true;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(389, 432);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(247, 27);
            dateTimePicker1.TabIndex = 19;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lblErrorXacNhanMK
            // 
            lblErrorXacNhanMK.AutoSize = true;
            lblErrorXacNhanMK.Location = new Point(707, 388);
            lblErrorXacNhanMK.Name = "lblErrorXacNhanMK";
            lblErrorXacNhanMK.Size = new Size(50, 20);
            lblErrorXacNhanMK.TabIndex = 21;
            lblErrorXacNhanMK.Text = "label7";
            // 
            // txtXacNhanMK
            // 
            txtXacNhanMK.Location = new Point(707, 428);
            txtXacNhanMK.Margin = new Padding(3, 4, 3, 4);
            txtXacNhanMK.Name = "txtXacNhanMK";
            txtXacNhanMK.PasswordChar = '*';
            txtXacNhanMK.PlaceholderText = "Mật khẩu";
            txtXacNhanMK.Size = new Size(157, 27);
            txtXacNhanMK.TabIndex = 20;
            txtXacNhanMK.TextChanged += txtXacNhanMK_TextChanged;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1048, 653);
            Controls.Add(lblErrorXacNhanMK);
            Controls.Add(txtXacNhanMK);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnDangKy);
            Controls.Add(btnHuy);
            Controls.Add(lblErrorNgaySinh);
            Controls.Add(lblErrorTenDangNhap);
            Controls.Add(txtUserName);
            Controls.Add(lblErrorMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblErrorSDT);
            Controls.Add(txtSDT);
            Controls.Add(lblErrorEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblErrorLop);
            Controls.Add(txtLop);
            Controls.Add(lblErrorHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblErrorMaSv);
            Controls.Add(txtMaSV);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormRegister";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMaSV;
        private Label lblErrorMaSv;
        private Label lblErrorHoTen;
        private TextBox txtHoTen;
        private Label lblErrorLop;
        private TextBox txtLop;
        private Label lblErrorEmail;
        private TextBox txtEmail;
        private Label lblErrorSDT;
        private TextBox txtSDT;
        private Label lblErrorMatKhau;
        private TextBox txtMatKhau;
        private Label lblErrorTenDangNhap;
        private TextBox txtUserName;
        private Label lblErrorNgaySinh;
        private Button btnHuy;
        private Button btnDangKy;
        private DateTimePicker dateTimePicker1;
        private Label lblErrorXacNhanMK;
        private TextBox txtXacNhanMK;
    }
}
