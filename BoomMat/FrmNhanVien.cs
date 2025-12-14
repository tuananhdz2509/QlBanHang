using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_BooMat;
using DTO_BooMat;

namespace BoomMat
{
    public partial class FrmNhanVien : Form
    {
        BLL_NhanVien bll = new BLL_NhanVien();
        int maNV = 0;
        public FrmNhanVien()
        {
            InitializeComponent();
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            LoadDS();
            cboVaiTro.Items.Add("QuanLy");
            cboVaiTro.Items.Add("NhanVien");
        }
        private void LoadDS()
        {
            dgvDanhSach.DataSource = bll.LayDanhSach();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            DTO_NhanVien nv = new DTO_NhanVien(txtHoTen.Text, txtMatKhau.Text, cboVaiTro.Text);
            if (bll.Them(nv))
            {
                MessageBox.Show("Thêm thành công!");
                LoadDS();
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            DTO_NhanVien nv = new DTO_NhanVien(maNV, txtHoTen.Text, txtMatKhau.Text, cboVaiTro.Text);
            if (bll.Sua(nv))
            {
                MessageBox.Show("Sửa thành công!");
                LoadDS();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maNV != 0 && bll.Xoa(maNV))
            {
                MessageBox.Show("Xóa thành công!");
                LoadDS();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvDanhSach.DataSource = bll.TimKiem(txtTimKiem.Text);
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                maNV = Convert.ToInt32(row.Cells["MaNV"].Value);
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtMatKhau.Text = row.Cells["MatKhau"].Value.ToString();
                cboVaiTro.Text = row.Cells["VaiTro"].Value.ToString();
            }
        }
    }
}
