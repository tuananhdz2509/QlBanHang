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
    public partial class FrmSanPham : Form
    {
        private BLL_SanPham bll = new BLL_SanPham();
        private int maSP = -1;
        public FrmSanPham()
        {
            InitializeComponent();
        }

        private void FrmSanPham_Load(object sender, EventArgs e)
        {
            dgvDanhSach.DataSource = bll.LayDanhSach();
            cboLoaiSanPham.Items.AddRange(new string[] { "Chuột", "Bàn Phím", "Màn Hình", "Tai Nghe", "CPU", "Ram", "Main Board" });
            cboLoaiSanPham.SelectedIndex = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            DTO_SanPham sp = new DTO_SanPham(
       txtTenSanPham.Text,
       cboLoaiSanPham.Text,
       txtDungTich.Text,
       dateTimeHanSuDung.Value,
       decimal.Parse(txtGiaNhap.Text),
       decimal.Parse(txtGiaBan.Text)
   );

            if (bll.ThemSanPham(sp))
            {
                MessageBox.Show("Thêm thành công!");
                dgvDanhSach.DataSource = bll.LayDanhSach();
            }
            else MessageBox.Show("Thêm thất bại!");

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maSP == -1) return;
            DTO_SanPham sp = new DTO_SanPham
            {
                MaSP = maSP,
                TenSP = txtTenSanPham.Text,
                Loai = cboLoaiSanPham.Text,
                DungTich = txtDungTich.Text,
                HanSuDung = dateTimeHanSuDung.Value,
                GiaNhap = decimal.Parse(txtGiaNhap.Text),
                GiaBan = decimal.Parse(txtGiaBan.Text)
            };

            if (bll.CapNhatSanPham(sp))
            {
                MessageBox.Show("Cập nhật thành công!");
                dgvDanhSach.DataSource = bll.LayDanhSach();
            }
            else MessageBox.Show("Cập nhật thất bại!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maSP == -1) return;
            if (bll.XoaSanPham(maSP))
            {
                MessageBox.Show("Xoá thành công!");
                dgvDanhSach.DataSource = bll.LayDanhSach();
            }
            else MessageBox.Show("Xoá thất bại!");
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
                maSP = int.Parse(dgvDanhSach.Rows[e.RowIndex].Cells["MaSP"].Value.ToString());
                txtTenSanPham.Text = dgvDanhSach.Rows[e.RowIndex].Cells["TenSP"].Value.ToString();
                cboLoaiSanPham.Text = dgvDanhSach.Rows[e.RowIndex].Cells["Loai"].Value.ToString();
                txtDungTich.Text = dgvDanhSach.Rows[e.RowIndex].Cells["DungTich"].Value.ToString();
                dateTimeHanSuDung.Value = Convert.ToDateTime(dgvDanhSach.Rows[e.RowIndex].Cells["HanSuDung"].Value);
                txtGiaNhap.Text = dgvDanhSach.Rows[e.RowIndex].Cells["GiaNhap"].Value.ToString();
                txtGiaBan.Text = dgvDanhSach.Rows[e.RowIndex].Cells["GiaBan"].Value.ToString();
            }
        }

        private void cboLoaiSanPham_SelectedIndexChanged(object sender, EventArgs e)
        { }
        }
    }

