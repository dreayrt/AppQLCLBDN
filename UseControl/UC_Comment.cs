using Microsoft.EntityFrameworkCore;
using QL_CLB_DN.Models;
using System;
using System.Windows.Forms;
using System.Xml;

namespace QL_CLB_DN.UseControl
{
    public partial class UC_Comment : UserControl
    {
        private string maTB;
        public UC_Comment(string maTB)
        {
            InitializeComponent();
            this.maTB = maTB;
        }
        public UC_Comment()
        {
            InitializeComponent();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void UC_Comment_Load(object sender, EventArgs e)
        {
            
        }
        public event EventHandler BinhLuanDaGui;
        private void btnComment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Bạn chưa nhập nội dung để bình luận", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var db = new QLCLBDNContext())
            {
                string maSV = Session.masv;
                string maBL = "BL" + (db.BinhLuanThongBaos.Count() + 1).ToString("00");

                var comment = new BinhLuanThongBao
                {
                    MaBL = maBL,
                    MaSV = maSV,
                    MaTB = maTB,
                    NoiDung = txtComment.Text.Trim(),
                    NgayBinhLuan = DateOnly.FromDateTime(DateTime.Now),
                };
                db.BinhLuanThongBaos.Add(comment);
                db.SaveChanges();

                BinhLuanDaGui?.Invoke(this, EventArgs.Empty);

                MessageBox.Show("Bình luận đã được gửi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtComment.Clear();
                

            }
        }
    }
}
