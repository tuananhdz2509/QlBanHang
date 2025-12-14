using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO_BooMat;


namespace BoomMat
{
    public partial class FrmMain : Form
    {
        private DTO_NhanVien nhanVienHienTai;
        public FrmMain(DTO_NhanVien nv)
        {
            InitializeComponent();
            nhanVienHienTai = nv;
            this.IsMdiContainer = true; // Add this line

        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {

        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            FrmSanPham frm = new FrmSanPham();
            frm.StartPosition = FormStartPosition.CenterScreen; // Đặt giữa màn hình
            frm.Show(); // Mở như cửa sổ riêng biệt
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            FrmNhanVien frm = new FrmNhanVien();
            frm.StartPosition = FormStartPosition.CenterScreen; // Đặt giữa màn hình
            frm.Show(); // Mở như cửa sổ riêng biệt
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            frmPhieuNhap frm = new frmPhieuNhap();
            frm.StartPosition = FormStartPosition.CenterScreen; // Đặt giữa màn hình
            frm.Show(); // Mở như cửa sổ riêng biệt
        }

        private void BtnNhanVien_Click(object sender, EventArgs e)
        {
        }

        private void btnPhieuXuat_Click(object sender, EventArgs e)
        {
            frmPhieuXuat frm = new frmPhieuXuat();
            frm.StartPosition = FormStartPosition.CenterScreen; // Đặt giữa màn hình
            frm.Show(); // Mở như cửa sổ riêng biệt
        }

        private void btnNCC_Click(object sender, EventArgs e)
        {
            FrmNhaCungCap frm = new FrmNhaCungCap();
            frm.StartPosition = FormStartPosition.CenterScreen; // Đặt giữa màn hình
            frm.Show(); // Mở như cửa sổ riêng biệt
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
           frmThongKe frm = new frmThongKe();
            frm.StartPosition = FormStartPosition.CenterScreen; // Đặt giữa màn hình
            frm.Show(); // Mở như cửa sổ riêng biệt
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form Main

            FrmLogin dangNhap = new FrmLogin(); // Tạo lại form đăng nhập
            dangNhap.Show(); // Hiện lại form đăng nhập
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
