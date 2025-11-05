using QL_CLB_DN.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_CLB_DN
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var db = new QLCLBDNContext())
            {
                var user = db.TaiKhoanNguoiDungs.Where(u => u.TenDangNhap == txtUser.Text.Trim()).FirstOrDefault();
                if (user == null)
                {
                    lblErrorUserName.Text = $"User name: '{txtUser.Text}' không tồn tại";
                    lblErrorUserName.ForeColor = Color.Red;
                    return;
                }
                else
                {
                    lblErrorUserName.Text = string.Empty;
                    if (txtPass.Text.Trim() == user.MatKhau)
                    {
                        lblErrorPass.Text = string.Empty;
                        //chuyen trang
                        if (user.QuyenHan == "Admin" || user.QuyenHan == "QuanLy")
                        {
                            Session.nameAdminOrQL = txtUser.Text;
                            FormAdminQL formAdminQl = new FormAdminQL();
                            this.Hide();
                            formAdminQl.ShowDialog();                          
                        }
                        else
                        {
                            Session.nameAdminOrQL = txtUser.Text;
                            Session.masv = user.MaSV;
                            FormThanhVien formThanhVien = new FormThanhVien();
                            this.Hide();
                            formThanhVien.ShowDialog();
                        }

                    }
                    else
                    {
                        lblErrorPass.Text = "Sai mật khẩu";
                        lblErrorPass.ForeColor = Color.Red;
                        return;
                    }
                }
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormRegister formRegister = new FormRegister();
            formRegister.ShowDialog();

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            lblErrorPass.Text = string.Empty;
            lblErrorUserName.Text = string.Empty;
        }
    }
}
