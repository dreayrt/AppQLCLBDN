namespace QL_CLB_DN.UseControl
{
    partial class UC_ChiTietBaiViet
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblNoiDung = new Label();
            lblNgayDang = new Label();
            flowChiTiet = new FlowLayoutPanel();
            lblMaCLB = new Label();
            lblMaTB = new Label();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.DarkBlue;
            lblTieuDe.Location = new Point(37, 54);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(63, 25);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "label2";
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Location = new Point(37, 92);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(50, 20);
            lblNoiDung.TabIndex = 2;
            lblNoiDung.Text = "label3";
            // 
            // lblNgayDang
            // 
            lblNgayDang.AutoSize = true;
            lblNgayDang.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblNgayDang.ForeColor = Color.Gray;
            lblNgayDang.Location = new Point(37, 122);
            lblNgayDang.Name = "lblNgayDang";
            lblNgayDang.Size = new Size(48, 20);
            lblNgayDang.TabIndex = 3;
            lblNgayDang.Text = "label4";
            lblNgayDang.Click += lblNgayDang_Click;
            // 
            // flowChiTiet
            // 
            flowChiTiet.AutoScroll = true;
            flowChiTiet.Location = new Point(37, 204);
            flowChiTiet.Name = "flowChiTiet";
            flowChiTiet.Size = new Size(387, 248);
            flowChiTiet.TabIndex = 4;
            // 
            // lblMaCLB
            // 
            lblMaCLB.AutoSize = true;
            lblMaCLB.ForeColor = Color.DarkRed;
            lblMaCLB.Location = new Point(37, 164);
            lblMaCLB.Name = "lblMaCLB";
            lblMaCLB.Size = new Size(50, 20);
            lblMaCLB.TabIndex = 6;
            lblMaCLB.Text = "label4";
            // 
            // lblMaTB
            // 
            lblMaTB.AutoSize = true;
            lblMaTB.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMaTB.ForeColor = Color.DarkGreen;
            lblMaTB.Location = new Point(37, 18);
            lblMaTB.Name = "lblMaTB";
            lblMaTB.Size = new Size(50, 20);
            lblMaTB.TabIndex = 5;
            lblMaTB.Text = "label3";
            // 
            // UC_ChiTietBaiViet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            Controls.Add(lblMaCLB);
            Controls.Add(lblMaTB);
            Controls.Add(flowChiTiet);
            Controls.Add(lblNgayDang);
            Controls.Add(lblNoiDung);
            Controls.Add(lblTieuDe);
            Name = "UC_ChiTietBaiViet";
            Size = new Size(730, 573);
            Load += UC_ChiTietBaiViet_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTieuDe;
        private Label lblNoiDung;
        private Label lblNgayDang;
        private FlowLayoutPanel flowChiTiet;
        private Label lblMaCLB;
        private Label lblMaTB;
    }
}
