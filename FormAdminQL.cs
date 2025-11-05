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
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN
{
    public partial class FormAdminQL : Form
    {
        public FormAdminQL()
        {
            InitializeComponent();
        }

        private void FormAdminQL_Load(object sender, EventArgs e)
        {
            LoadDataToGrid();
            using (var db = new QLCLBDNContext())
            {
                lblNameQLOrAdmin.Text = Session.nameAdminOrQL;
                var userList = db.ThanhViens
                        .Include(tv => tv.TaiKhoanNguoiDungs)
                        .ToList();

                HashSet<string> quyenDaCo = new HashSet<string>();
                foreach (var item in userList)
                {
                    cboMaSV.Items.Add(item.MaSV);
                    cboXoa.Items.Add(item.MaSV);
                    var firstAccount = item.TaiKhoanNguoiDungs.FirstOrDefault();
                    string quyenHan = firstAccount != null ? firstAccount.QuyenHan : "Không có quyền";

                    if (!quyenDaCo.Contains(quyenHan))
                    {
                        cboQuyenHan.Items.Add(quyenHan);
                        quyenDaCo.Add(quyenHan);

                    }
                }
            }
        }

        private void LoadDataToGrid()
        {
            using (var db = new QLCLBDNContext())
            {
                var list = db.ThanhViens
                             .Include(tv => tv.TaiKhoanNguoiDungs)
                             .Select(tv => new
                             {
                                 MaSV = tv.MaSV,
                                 HoTen = tv.HoTen,
                                 Lop = tv.Lop,
                                 Email = tv.Email,
                                 SDT = tv.SDT,
                                 NgaySinh = tv.NgaySinh.HasValue
                                            ? tv.NgaySinh.Value.ToDateTime(TimeOnly.MinValue).ToString("dd/MM/yyyy")
                                            : "",
                                 QuyenHan = tv.TaiKhoanNguoiDungs.FirstOrDefault().QuyenHan ?? "Không có quyền"
                             })
                             .ToList();
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = list;
            }
        }
        private bool isDateSelected = false;

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (cboMaSV.SelectedIndex == -1)
            {
                MessageBox.Show("bạn chưa chọn mã sinh viên để cập nhật sinh viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            using (var db = new QLCLBDNContext())
            {
                if (cboMaSV.SelectedItem == null)
                {
                    return;
                }
                var thanhVien = db.ThanhViens.Where(tv => tv.MaSV == cboMaSV.Text).FirstOrDefault();

                if (thanhVien == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }
                if (!string.IsNullOrWhiteSpace(txtNameUpdate.Text))
                    thanhVien.HoTen = txtNameUpdate.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtLop.Text))
                    thanhVien.Lop = txtLop.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtSDT.Text))
                    thanhVien.SDT = txtSDT.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                    thanhVien.Email = txtEmail.Text.Trim();
                if (isDateSelected)
                {
                    thanhVien.NgaySinh = DateOnly.FromDateTime(dateTimePicker1.Value);
                }

                var taiKhoanNguoiDung = db.TaiKhoanNguoiDungs.Where(tv => tv.MaSV == cboMaSV.Text).FirstOrDefault();

                if (cboQuyenHan.SelectedItem != null)
                {
                    taiKhoanNguoiDung.QuyenHan = cboQuyenHan.Text.Trim();
                }

                db.SaveChanges();
                LoadDataToGrid();
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            isDateSelected = true; // Người dùng đã chọn ngày
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cboXoa.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn mã sinh viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maSV = cboXoa.Text;

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn xóa toàn bộ thông tin của sinh viên có mã '{maSV}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (var db = new QLCLBDNContext())
            {
                var binhLuans = db.BinhLuanThongBaos.Where(b => b.MaSV == maSV).ToList();
                db.BinhLuanThongBaos.RemoveRange(binhLuans);

                var thamDuSuKiens = db.ThamDuSuKiens.Where(t => t.MaSV == maSV).ToList();
                db.ThamDuSuKiens.RemoveRange(thamDuSuKiens);

                var thamGiaClbs = db.ThamGiaCLBs.Where(t => t.MaSV == maSV).ToList();
                db.ThamGiaCLBs.RemoveRange(thamGiaClbs);

                var taiKhoans = db.TaiKhoanNguoiDungs.Where(t => t.MaSV == maSV).ToList();
                db.TaiKhoanNguoiDungs.RemoveRange(taiKhoans);

                var user = db.ThanhViens.FirstOrDefault(tv => tv.MaSV == maSV);
                if (user != null)
                    db.ThanhViens.Remove(user);

                db.SaveChanges();

                MessageBox.Show("Đã xóa toàn bộ thông tin của sinh viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                LoadDataToGrid();
                cboMaSV.SelectedIndex = -1;
                cboXoa.SelectedIndex = -1;
                cboQuyenHan.SelectedIndex = -1;
                txtNameUpdate.Clear();
                txtLop.Clear();
                txtSDT.Clear();
                txtEmail.Clear();
            }
        }
    }
}
