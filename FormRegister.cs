using QL_CLB_DN.Models;
using System.Runtime.Intrinsics.Arm;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace QL_CLB_DN
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblErrorMaSv.Text = string.Empty;
            lblErrorHoTen.Text = string.Empty;
            lblErrorLop.Text = string.Empty;
            lblErrorEmail.Text = string.Empty;
            lblErrorMatKhau.Text = string.Empty;
            lblErrorNgaySinh.Text = string.Empty;
            lblErrorSDT.Text = string.Empty;
            lblErrorTenDangNhap.Text = string.Empty;
            lblErrorXacNhanMK.Text = string.Empty;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            validateLop();
            validateSDT();
            validHoTen();
            validMaSV();
            ValidateDateOfBirth();
            ValidatePassword();
            ValidateConfirmPassword();
            ValidateUserName();
            validateEmail();

            bool hasErrors = !string.IsNullOrWhiteSpace(lblErrorMaSv.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorEmail.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorSDT.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorTenDangNhap.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorMatKhau.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorXacNhanMK.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorNgaySinh.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorHoTen.Text) ||
                          !string.IsNullOrWhiteSpace(lblErrorLop.Text);

            if (hasErrors)
            {
                MessageBox.Show("Vui lòng kiểm tra lại các thông tin đã nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new QLCLBDNContext())
            {
                string maSV = txtMaSV.Text;
                string hoTen = txtHoTen.Text;
                string email = txtEmail.Text;
                string sodienthoai = txtSDT.Text;
                string userName = txtUserName.Text;
                string password = txtMatKhau.Text;
                string quyenHan = "";
                string lop = txtLop.Text;
                DateOnly? ngaysinh = DateOnly.FromDateTime(dateTimePicker1.Value);
                string[] part = email.Split('@');
                if (part[1] == "company.com" && part.Length == 2)
                {
                    if (part[0].StartsWith("admin"))
                    {
                        quyenHan = "ADMIN";
                    }
                    else
                    {
                        quyenHan = "QuanLy";
                    }
                }
                else
                {
                    quyenHan = "ThanhVien";
                }
                TaiKhoanNguoiDung taikhoan = new TaiKhoanNguoiDung()
                {
                    TenDangNhap = userName,
                    MatKhau = password,
                    QuyenHan = quyenHan,
                    MaSV = maSV

                };
                db.TaiKhoanNguoiDungs.Add(taikhoan);
                ThanhVien thanhVien = new ThanhVien()
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = ngaysinh,
                    Lop = lop,
                    Email = email,
                    SDT = sodienthoai

                };
                db.ThanhViens.Add(thanhVien);
                db.SaveChanges();

                MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();

            }
        }

        private void txtMaSV_TextChanged(object sender, EventArgs e)
        {
            validMaSV();
        }

        bool isDateSelected = false;
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            isDateSelected = true;
            ValidateDateOfBirth();
        }
        private void txtLop_TextChanged(object sender, EventArgs e)
        {
            validateLop();
        }
        private void txtSDT_TextChanged(object sender, EventArgs e)
        {
            validateSDT();
        }
        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            ValidateUserName();
        }
        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {
            ValidatePassword();
        }
        private void txtXacNhanMK_TextChanged(object sender, EventArgs e)
        {
            ValidateConfirmPassword();
        }
        private void txtHoTen_Leave(object sender, EventArgs e)
        {
            validHoTen();
        }
        //Cac ham validation
        private void validMaSV()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                lblErrorMaSv.Text = "Vui lòng không để trống mã sinh viên!";
                lblErrorMaSv.ForeColor = Color.Red;
                return;
            }
            using (var db = new QLCLBDNContext())
            {
                var user = db.ThanhViens.Where(id => id.MaSV == txtMaSV.Text).FirstOrDefault();
                if (user != null)
                {
                    lblErrorMaSv.Text = "Mã sinh viên đã tồn tại!";
                    lblErrorMaSv.ForeColor = Color.Red;
                    return;
                }
                else
                {
                    lblErrorMaSv.Text = string.Empty;
                }
            }
        }
        bool IsValidName(string name)
        {
            string pattern = @"^[A-Za-zÀ-ỹ\s]+$";
            return Regex.IsMatch(name, pattern);
        }
        private void validHoTen()
        {
            using (var db = new QLCLBDNContext())
            {
                var user = db.ThanhViens.Any(u => u.HoTen == txtHoTen.Text.Trim());
                if (string.IsNullOrEmpty(txtHoTen.Text))
                {
                    lblErrorHoTen.Text = "Vui lòng không để trống họ tên sinh viên!";
                    lblErrorHoTen.ForeColor = Color.Red;
                    return;
                }
                if (!IsValidName(txtHoTen.Text))
                {
                    lblErrorHoTen.Text = "Họ tên không được chứa số hoặc ký tự đặc biệt!";
                    lblErrorHoTen.ForeColor = Color.Red;
                    return;
                }
                if (user)
                {
                    lblErrorHoTen.Text = "1 sinh viên không thể đăng ký 2 tài khoản";
                    txtHoTen.ForeColor = Color.Red;
                    return;
                }
                lblErrorHoTen.Text = string.Empty;
            }
        }
        private void ValidateDateOfBirth()
        {
            if (!isDateSelected)
            {
                lblErrorNgaySinh.Text = "Bạn chưa chọn ngày tháng năm sinh kìa";
                lblErrorNgaySinh.ForeColor = Color.Red;
            }
            else
            {
                int age = DateTime.Now.Year - dateTimePicker1.Value.Year;
                if (age > 100)
                {
                    lblErrorNgaySinh.Text = $"Bạn có chọn lộn không bạn: {age} à";
                    lblErrorNgaySinh.ForeColor = Color.Red;
                }
                else
                {
                    lblErrorNgaySinh.Text = string.Empty;
                }
            }
        }
        private void validateLop()
        {
            if (string.IsNullOrWhiteSpace(txtLop.Text))
            {
                lblErrorLop.Text = "Vui lòng không để trống lớp!";
                lblErrorLop.ForeColor = Color.Red;
            }
            else
            {
                lblErrorLop.Text = string.Empty;
            }
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }


        }
        private void validateEmail()
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblErrorEmail.Text = "Vui lòng không để trống email!";
                lblErrorEmail.ForeColor = Color.Red;
                return;
            }
            else
            {
                lblErrorEmail.Text = string.Empty;

            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            validateEmail();
            if (!IsValidEmail(txtEmail.Text))
            {
                lblErrorEmail.Text = "Email không hợp lệ!";
                lblErrorEmail.ForeColor = Color.Red;
            }
            else
            {
                lblErrorEmail.Text = string.Empty;
            }

        }


        private void validateSDT()
        {
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                lblErrorSDT.Text = "Vui lòng không để trống số điện thoại!";
                lblErrorSDT.ForeColor = Color.Red;
            }
            else if (!Regex.IsMatch(txtSDT.Text, @"^\d{10}$"))
            {
                lblErrorSDT.Text = "SDT chỉ được chứa số và không quá 10 ký tự";
                lblErrorSDT.ForeColor = Color.Red;
            }
            else
            {
                lblErrorSDT.Text = string.Empty;
            }
        }



        private void ValidateUserName()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                lblErrorTenDangNhap.Text = "Vui lòng không để trống User Name!";
                lblErrorTenDangNhap.ForeColor = Color.Red;
            }
            else
            {
                using (var db = new QLCLBDNContext())
                {
                    if (db.TaiKhoanNguoiDungs.Any(name => name.TenDangNhap == txtUserName.Text))
                    {
                        lblErrorTenDangNhap.Text = "Tên user đã tồn tại";
                        lblErrorTenDangNhap.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblErrorTenDangNhap.Text = string.Empty;
                    }
                }
            }
        }


        private void ValidatePassword()
        {
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                lblErrorMatKhau.Text = "Vui lòng không để trống Password!";
                lblErrorMatKhau.ForeColor = Color.Red;
            }
            else if (txtMatKhau.Text.Length < 6)
            {
                lblErrorMatKhau.Text = "Mật khẩu phải có ít nhất 6 ký tự!";
                lblErrorMatKhau.ForeColor = Color.Red;
            }
            else if (!txtMatKhau.Text.Any(char.IsUpper))
            {
                lblErrorMatKhau.Text = "Mật khẩu phải có ký tự in hoa!";
                lblErrorMatKhau.ForeColor = Color.Red;
            }
            else if (!txtMatKhau.Text.Any(char.IsDigit))
            {
                lblErrorMatKhau.Text = "Mật khẩu phải có chữ số!";
                lblErrorMatKhau.ForeColor = Color.Red;
            }
            else if (!txtMatKhau.Text.Any(c => !char.IsLetterOrDigit(c)))
            {
                lblErrorMatKhau.Text = "Mật khẩu phải có ký tự đặc biệt!";
                lblErrorMatKhau.ForeColor = Color.Red;
            }
            else
            {
                lblErrorMatKhau.Text = string.Empty;
            }
            ValidateConfirmPassword();
        }

        private void ValidateConfirmPassword()
        {
            if (string.IsNullOrWhiteSpace(txtXacNhanMK.Text))
            {
                lblErrorXacNhanMK.Text = "Vui lòng không để trống xác nhận password!";
                lblErrorXacNhanMK.ForeColor = Color.Red;
            }
            else if (txtXacNhanMK.Text != txtMatKhau.Text)
            {
                lblErrorXacNhanMK.Text = "Mật khẩu không khớp!";
                lblErrorXacNhanMK.ForeColor = Color.Red;
            }
            else
            {
                lblErrorXacNhanMK.Text = string.Empty;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin formLogin = new FormLogin();  
            formLogin.ShowDialog();
        }

       
    }
}
