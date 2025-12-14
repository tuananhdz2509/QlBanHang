using System;
using System.Windows.Forms;
using DTO_BooMat;
using BLL_BooMat;

namespace BoomMat
{
    public partial class FrmLogin : Form
    {
        public static DTO_NhanVien NhanVienDangNhap;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // Ẩn mật khẩu khi form mở
            txtTenMatKhau.UseSystemPasswordChar = true;
            txtTenMatKhau.Multiline = false; // ✅ BẮT BUỘC để mật khẩu ẩn được
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaNhanVien.Text.Trim(), out int maNV))
            {
                MessageBox.Show("Mã nhân viên phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string matKhau = txtTenMatKhau.Text.Trim();
            DTO_NhanVien nv = BLL_DangNhap.Instance.DangNhap(maNV, matKhau);

            if (nv != null)
            {
                NhanVienDangNhap = nv;
                FrmMain frm = new FrmMain(nv);
                this.Hide();
                frm.Show();
            }
            else
            {
                MessageBox.Show("Sai mã nhân viên hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            // Hiện hoặc ẩn mật khẩu tùy theo trạng thái RadioButton
            txtTenMatKhau.UseSystemPasswordChar = !radioButton1.Checked;
        }

        // Các hàm bắt buộc khai báo nếu có gắn event trong Designer
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void txtTenMatKhau_TextChanged(object sender, EventArgs e) { }
    }
}
