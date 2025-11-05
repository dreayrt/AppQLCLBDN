namespace QL_CLB_DN
{
    partial class FormLogin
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
            label1 = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            lblErrorUserName = new Label();
            lblErrorPass = new Label();
            button1 = new Button();
            btnLogin = new Button();
            button2 = new Button();
            btnDangKy = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F);
            label1.Location = new Point(307, 28);
            label1.Name = "label1";
            label1.Size = new Size(266, 62);
            label1.TabIndex = 0;
            label1.Text = "Đăng Nhập";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(307, 176);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(250, 27);
            txtUser.TabIndex = 1;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(307, 252);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.Size = new Size(250, 27);
            txtPass.TabIndex = 2;
            // 
            // lblErrorUserName
            // 
            lblErrorUserName.AutoSize = true;
            lblErrorUserName.Location = new Point(307, 133);
            lblErrorUserName.Name = "lblErrorUserName";
            lblErrorUserName.Size = new Size(50, 20);
            lblErrorUserName.TabIndex = 3;
            lblErrorUserName.Text = "label2";
            // 
            // lblErrorPass
            // 
            lblErrorPass.AutoSize = true;
            lblErrorPass.Location = new Point(307, 219);
            lblErrorPass.Name = "lblErrorPass";
            lblErrorPass.Size = new Size(50, 20);
            lblErrorPass.TabIndex = 4;
            lblErrorPass.Text = "label3";
            // 
            // button1
            // 
            button1.Location = new Point(231, 333);
            button1.Name = "button1";
            button1.Size = new Size(97, 42);
            button1.TabIndex = 5;
            button1.Text = "Hủy";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(398, 333);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(97, 42);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // button2
            // 
            button2.Location = new Point(672, 350);
            button2.Name = "button2";
            button2.Size = new Size(8, 8);
            button2.TabIndex = 7;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnDangKy
            // 
            btnDangKy.Location = new Point(556, 333);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(97, 42);
            btnDangKy.TabIndex = 8;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = true;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(861, 469);
            Controls.Add(btnDangKy);
            Controls.Add(button2);
            Controls.Add(btnLogin);
            Controls.Add(button1);
            Controls.Add(lblErrorPass);
            Controls.Add(lblErrorUserName);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(label1);
            Name = "FormLogin";
            Text = "FormLogin";
            Load += FormLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUser;
        private TextBox txtPass;
        private Label lblErrorUserName;
        private Label lblErrorPass;
        private Button button1;
        private Button btnLogin;
        private Button button2;
        private Button btnDangKy;
    }
}