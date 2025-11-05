namespace QL_CLB_DN.UseControl
{
    partial class UC_Comment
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
            btnComment = new Button();
            label1 = new Label();
            txtComment = new TextBox();
            SuspendLayout();
            // 
            // btnComment
            // 
            btnComment.Location = new Point(25, 125);
            btnComment.Name = "btnComment";
            btnComment.Size = new Size(148, 57);
            btnComment.TabIndex = 0;
            btnComment.Text = "Bình Luận";
            btnComment.UseVisualStyleBackColor = true;
            btnComment.Click += btnComment_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 20);
            label1.Name = "label1";
            label1.Size = new Size(136, 20);
            label1.TabIndex = 1;
            label1.Text = "Nội dung bình luận";
            // 
            // txtComment
            // 
            txtComment.Location = new Point(25, 63);
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(431, 27);
            txtComment.TabIndex = 2;
            txtComment.TextChanged += textBox1_TextChanged;
            // 
            // UC_Comment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtComment);
            Controls.Add(label1);
            Controls.Add(btnComment);
            Name = "UC_Comment";
            Size = new Size(543, 218);
            Load += UC_Comment_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnComment;
        private Label label1;
        private TextBox txtComment;
    }
}
