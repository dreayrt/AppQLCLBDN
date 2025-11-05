namespace QL_CLB_DN
{
    partial class FormAdminQL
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
            lblNameQLOrAdmin = new Label();
            dataGridView1 = new DataGridView();
            MaSvColumn = new DataGridViewTextBoxColumn();
            hoTenColumn = new DataGridViewTextBoxColumn();
            LopColumn = new DataGridViewTextBoxColumn();
            NgaySinhColumn = new DataGridViewTextBoxColumn();
            EmailColumn = new DataGridViewTextBoxColumn();
            SDTColumn = new DataGridViewTextBoxColumn();
            quyenHanColumn = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            dateTimePicker1 = new DateTimePicker();
            btnCapNhat = new Button();
            txtSDT = new TextBox();
            txtEmail = new TextBox();
            txtLop = new TextBox();
            txtNameUpdate = new TextBox();
            cboQuyenHan = new ComboBox();
            cboMaSV = new ComboBox();
            groupBox2 = new GroupBox();
            btnXoa = new Button();
            cboXoa = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblNameQLOrAdmin
            // 
            lblNameQLOrAdmin.AutoSize = true;
            lblNameQLOrAdmin.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNameQLOrAdmin.Location = new Point(37, 24);
            lblNameQLOrAdmin.Name = "lblNameQLOrAdmin";
            lblNameQLOrAdmin.Size = new Size(76, 31);
            lblNameQLOrAdmin.TabIndex = 0;
            lblNameQLOrAdmin.Text = "label1";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { MaSvColumn, hoTenColumn, LopColumn, NgaySinhColumn, EmailColumn, SDTColumn, quyenHanColumn });
            dataGridView1.Location = new Point(92, 351);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(928, 245);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // MaSvColumn
            // 
            MaSvColumn.DataPropertyName = "MaSV";
            MaSvColumn.HeaderText = "Mã Sinh viên";
            MaSvColumn.MinimumWidth = 6;
            MaSvColumn.Name = "MaSvColumn";
            MaSvColumn.Width = 125;
            // 
            // hoTenColumn
            // 
            hoTenColumn.DataPropertyName = "HoTen";
            hoTenColumn.HeaderText = "Họ Tên";
            hoTenColumn.MinimumWidth = 6;
            hoTenColumn.Name = "hoTenColumn";
            hoTenColumn.Width = 125;
            // 
            // LopColumn
            // 
            LopColumn.DataPropertyName = "Lop";
            LopColumn.HeaderText = "Lớp";
            LopColumn.MinimumWidth = 6;
            LopColumn.Name = "LopColumn";
            LopColumn.Width = 125;
            // 
            // NgaySinhColumn
            // 
            NgaySinhColumn.DataPropertyName = "NgaySinh";
            NgaySinhColumn.HeaderText = "Ngày Sinh";
            NgaySinhColumn.MinimumWidth = 6;
            NgaySinhColumn.Name = "NgaySinhColumn";
            NgaySinhColumn.Width = 125;
            // 
            // EmailColumn
            // 
            EmailColumn.DataPropertyName = "Email";
            EmailColumn.HeaderText = "Email";
            EmailColumn.MinimumWidth = 6;
            EmailColumn.Name = "EmailColumn";
            EmailColumn.Width = 125;
            // 
            // SDTColumn
            // 
            SDTColumn.DataPropertyName = "SDT";
            SDTColumn.HeaderText = "Số điện thoại";
            SDTColumn.MinimumWidth = 6;
            SDTColumn.Name = "SDTColumn";
            SDTColumn.Width = 125;
            // 
            // quyenHanColumn
            // 
            quyenHanColumn.DataPropertyName = "QuyenHan";
            quyenHanColumn.HeaderText = "Quyền Hạn";
            quyenHanColumn.MinimumWidth = 6;
            quyenHanColumn.Name = "quyenHanColumn";
            quyenHanColumn.Width = 125;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(txtLop);
            groupBox1.Controls.Add(txtNameUpdate);
            groupBox1.Controls.Add(cboQuyenHan);
            groupBox1.Controls.Add(cboMaSV);
            groupBox1.Location = new Point(37, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(584, 237);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cập nhật";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(45, 201);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(206, 27);
            dateTimePicker1.TabIndex = 8;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(409, 202);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 29);
            btnCapNhat.TabIndex = 7;
            btnCapNhat.Text = "Xác nhận";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(357, 149);
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "Số điện thoại";
            txtSDT.Size = new Size(206, 27);
            txtSDT.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(357, 95);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(206, 27);
            txtEmail.TabIndex = 5;
            // 
            // txtLop
            // 
            txtLop.Location = new Point(45, 149);
            txtLop.Name = "txtLop";
            txtLop.PlaceholderText = "Lớp";
            txtLop.Size = new Size(206, 27);
            txtLop.TabIndex = 3;
            // 
            // txtNameUpdate
            // 
            txtNameUpdate.Location = new Point(45, 95);
            txtNameUpdate.Name = "txtNameUpdate";
            txtNameUpdate.PlaceholderText = "Họ tên";
            txtNameUpdate.Size = new Size(206, 27);
            txtNameUpdate.TabIndex = 2;
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Location = new Point(357, 41);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(206, 28);
            cboQuyenHan.TabIndex = 1;
            // 
            // cboMaSV
            // 
            cboMaSV.FormattingEnabled = true;
            cboMaSV.Location = new Point(45, 41);
            cboMaSV.Name = "cboMaSV";
            cboMaSV.Size = new Size(206, 28);
            cboMaSV.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(cboXoa);
            groupBox2.Location = new Point(656, 71);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(393, 237);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Xóa";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(151, 149);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xác nhận";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // cboXoa
            // 
            cboXoa.FormattingEnabled = true;
            cboXoa.Location = new Point(95, 95);
            cboXoa.Name = "cboXoa";
            cboXoa.Size = new Size(206, 28);
            cboXoa.TabIndex = 1;
            // 
            // FormAdminQL
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1074, 642);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(lblNameQLOrAdmin);
            Name = "FormAdminQL";
            Text = "FormAdminQL";
            Load += FormAdminQL_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNameQLOrAdmin;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DateTimePicker dateTimePicker1;
        private Button btnCapNhat;
        private TextBox txtSDT;
        private TextBox txtEmail;
        private TextBox txtLop;
        private TextBox txtNameUpdate;
        private ComboBox cboQuyenHan;
        private ComboBox cboMaSV;
        private Button btnXoa;
        private ComboBox cboXoa;
        private DataGridViewTextBoxColumn MaSvColumn;
        private DataGridViewTextBoxColumn hoTenColumn;
        private DataGridViewTextBoxColumn LopColumn;
        private DataGridViewTextBoxColumn NgaySinhColumn;
        private DataGridViewTextBoxColumn EmailColumn;
        private DataGridViewTextBoxColumn SDTColumn;
        private DataGridViewTextBoxColumn quyenHanColumn;
    }
}