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

namespace QL_CLB_DN.UseControl
{
    public partial class UC_ChiTietBaiViet : UserControl
    {
        private ThongBao thongBao;

        public UC_ChiTietBaiViet(ThongBao tb)
        {
            InitializeComponent();
            thongBao = tb;
        }
        public UC_ChiTietBaiViet()
        {
            InitializeComponent();
        }

        private void UC_ChiTietBaiViet_Load(object sender, EventArgs e)
        {
            if (thongBao != null)
            {
                // Gán thông tin bài viết vào các label có sẵn
                lblMaTB.Text = $"Mã TB: {thongBao.MaTB}";
                lblTieuDe.Text = thongBao.TieuDe;
                lblNoiDung.Text = thongBao.NoiDung;
                lblNgayDang.Text = $"Ngày đăng: {thongBao.NgayDang:dd/MM/yyyy}";
                lblMaCLB.Text = $"Mã CLB: {thongBao.MaCLB}";

                LoadBinhLuan(); // Gọi hàm hiển thị bình luận
            }
       

        }

        private void lblNgayDang_Click(object sender, EventArgs e)
        {

        }
      

        private void LoadBinhLuan()
        {
            for (int i = flowChiTiet.Controls.Count - 1; i >= 0; i--)
            {
                var control = flowChiTiet.Controls[i];
                if (control is Panel) 
                    flowChiTiet.Controls.RemoveAt(i);
            }

            using (var db = new QLCLBDNContext())
            {
                var comments = db.BinhLuanThongBaos
                                 .Where(c => c.MaTB == thongBao.MaTB)
                                 .OrderByDescending(c => c.NgayBinhLuan)
                                 .ToList();

                foreach (var cmt in comments)
                {
                    var sv = db.TaiKhoanNguoiDungs.FirstOrDefault(s => s.MaSV == cmt.MaSV);
                    string tenSV = sv != null ? sv.TenDangNhap : cmt.MaSV;

                    Panel pnlComment = new Panel
                    {
                        Width = flowChiTiet.Width - 40,
                        Height = 70,
                        BackColor = Color.WhiteSmoke,
                        BorderStyle = BorderStyle.FixedSingle,
                        Margin = new Padding(10, 5, 10, 5)
                    };

                    Label lblUser = new Label
                    {
                        Text = $"{tenSV} ({cmt.MaSV})",
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        ForeColor = Color.MidnightBlue,
                        Location = new Point(5, 5),
                        AutoSize = true
                    };

                    Label lblNoiDung = new Label
                    {
                        Text = cmt.NoiDung,
                        Font = new Font("Segoe UI", 9),
                        ForeColor = Color.Black,
                        Location = new Point(5, 25),
                        AutoSize = true
                    };

                    Label lblNgay = new Label
                    {
                        Text = $"{cmt.NgayBinhLuan:dd/MM/yyyy}",
                        Font = new Font("Segoe UI", 8, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Location = new Point(5, 45),
                        AutoSize = true
                    };

                    pnlComment.Controls.Add(lblUser);
                    pnlComment.Controls.Add(lblNoiDung);
                    pnlComment.Controls.Add(lblNgay);
                    flowChiTiet.Controls.Add(pnlComment);
                }
            }


        }
        public void RefreshComments()
        {
            LoadBinhLuan();
        }


    }

}
