namespace QL_CLB_DN
{
    partial class FormThanhVien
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
            lblNameThanhVien = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlComment = new Panel();
            pnlChiTiet = new Panel();
            SuspendLayout();
            // 
            // lblNameThanhVien
            // 
            lblNameThanhVien.AutoSize = true;
            lblNameThanhVien.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNameThanhVien.Location = new Point(12, 9);
            lblNameThanhVien.Name = "lblNameThanhVien";
            lblNameThanhVien.Size = new Size(91, 38);
            lblNameThanhVien.TabIndex = 2;
            lblNameThanhVien.Text = "label1";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 50);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(715, 604);
            flowLayoutPanel1.TabIndex = 1;
            flowLayoutPanel1.WrapContents = false;
            // 
            // pnlComment
            // 
            pnlComment.BackColor = SystemColors.ActiveBorder;
            pnlComment.BorderStyle = BorderStyle.FixedSingle;
            pnlComment.Location = new Point(748, 50);
            pnlComment.Name = "pnlComment";
            pnlComment.Size = new Size(585, 227);
            pnlComment.TabIndex = 3;
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.Location = new Point(754, 342);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Size = new Size(565, 300);
            pnlChiTiet.TabIndex = 4;
            // 
            // FormThanhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1331, 654);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlComment);
            Controls.Add(lblNameThanhVien);
            Controls.Add(flowLayoutPanel1);
            Name = "FormThanhVien";
            Text = "FormThanhVien";
            Load += FormThanhVien_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNameThanhVien;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel pnlComment;
        private Panel pnlChiTiet;
    }
}