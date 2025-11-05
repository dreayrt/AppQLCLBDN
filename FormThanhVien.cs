using QL_CLB_DN.Models;
using QL_CLB_DN.UseControl;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QL_CLB_DN
{
    public partial class FormThanhVien : Form
    {
        private UC_Comment ucComment;

        public FormThanhVien()
        {
            InitializeComponent();
        }


        private void FormThanhVien_Load(object sender, EventArgs e)
        {
            lblNameThanhVien.Text = Session.nameAdminOrQL ?? "Khách";
            LoadThongBao();

        }

        private void LoadThongBao()
        {
            flowLayoutPanel1.Controls.Clear();

            using (var db = new QLCLBDNContext())
            {
                var tbs = db.ThongBaos.OrderByDescending(tb => tb.NgayDang).ToList();
                foreach (var tb in tbs)
                {
                    // Tạo panel hiển thị thông báo
                    Panel pnl = new Panel
                    {
                        BorderStyle = BorderStyle.FixedSingle,
                        Width = flowLayoutPanel1.Width - 60,
                        Height = 140,
                        Padding = new Padding(10),
                        Margin = new Padding(10, 10, 10, 0),
                        BackColor = Color.White,
                        Cursor = Cursors.Hand
                    };
                    Label lblMaTB = new Label
                    {
                        Text = $"Mã TB: {tb.MaTB}",
                        Font = new Font("Segoe UI", 9, FontStyle.Regular),
                        ForeColor = Color.DarkGreen,
                        AutoSize = false,
                        Width = pnl.Width - 20,
                        Height = 20,
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    // Tiêu đề
                    Label lblTieuDe = new Label
                    {
                        Text = tb.TieuDe,
                        Font = new Font("Segoe UI", 11, FontStyle.Bold),
                        ForeColor = Color.DarkBlue,
                        AutoSize = false,
                        Width = pnl.Width - 20,
                        Height = 25,
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    // Nội dung
                    Label lblNoiDung = new Label
                    {
                        Text = tb.NoiDung,
                        Font = new Font("Segoe UI", 10),
                        ForeColor = Color.Black,
                        AutoSize = false,
                        Width = pnl.Width - 20,
                        Height = 25,
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    // Ngày đăng
                    Label lblNgay = new Label
                    {
                        Text = $"Ngày đăng: {tb.NgayDang:dd/MM/yyyy}",
                        Font = new Font("Segoe UI", 9, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        AutoSize = false,
                        Width = pnl.Width - 20,
                        Height = 20,
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    Label lblCLB = new Label
                    {
                        Text = $"Mã CLB: {tb.MaCLB}",
                        Font = new Font("Segoe UI", 9, FontStyle.Regular),
                        ForeColor = Color.DarkRed,
                        AutoSize = false,
                        Width = pnl.Width - 20,
                        Height = 20,
                        TextAlign = ContentAlignment.MiddleLeft
                    };

                    // Căn giữa nội dung trong panel
                    int totalLabelHeight = lblTieuDe.Height + lblNoiDung.Height + lblNgay.Height + 5;
                    int startY = (pnl.Height - totalLabelHeight) / 2;
                    int y = 10;
                    lblMaTB.Location = new Point(10, y);
                    y += lblMaTB.Height + 2;

                    lblTieuDe.Location = new Point(10, y);
                    y += lblTieuDe.Height + 2;

                    lblNoiDung.Location = new Point(10, y);
                    y += lblNoiDung.Height + 2;

                    lblNgay.Location = new Point(10, y);
                    y += lblNgay.Height + 2;

                    lblCLB.Location = new Point(10, y);

                    pnl.Controls.Add(lblMaTB);
                    pnl.Controls.Add(lblTieuDe);
                    pnl.Controls.Add(lblNoiDung);
                    pnl.Controls.Add(lblNgay);
                    pnl.Controls.Add(lblCLB);

                    pnl.Tag = tb;

                    foreach (Control ctrl in pnl.Controls)
                    {
                        ctrl.Click += (s, e) => Pnl_Click(pnl, e);
                    }
      
                    flowLayoutPanel1.Controls.Add(pnl);
                }
            }
        }

        private void Pnl_Click(object sender, EventArgs e)
        {
            var tb = (sender as Control).Tag as ThongBao;
            if (tb != null)
            {
                pnlComment.Controls.Clear();
                pnlChiTiet.Controls.Clear();
                UC_ChiTietBaiViet uC_ChiTiet = new UC_ChiTietBaiViet(tb)
                {
                    Dock = DockStyle.Fill,

                };
                pnlChiTiet.Controls.Add(uC_ChiTiet);

                UC_Comment uC_Comment = new UC_Comment(tb.MaTB)
                {
                    Dock = DockStyle.Fill
                };
                pnlComment.Controls.Add(uC_Comment);

                uC_Comment.BinhLuanDaGui += (s, ev) =>
                {
                    uC_ChiTiet.RefreshComments();
                };


            }
        }

    }
}
