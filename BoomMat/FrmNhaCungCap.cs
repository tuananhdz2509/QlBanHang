using System;
using System.Windows.Forms;
using BLL_BooMat;
using DTO_BooMat;

namespace BoomMat
{
    public partial class FrmNhaCungCap : Form
    {
        BLL_NhaCungCap bll = new BLL_NhaCungCap();

        public FrmNhaCungCap()
        {
            InitializeComponent();
        }

        private void FrmNhaCungCap_Load(object sender, EventArgs e)
        {
            txtMaNhaCungCap.Visible = false;
            dgvDanhSach.DataSource = bll.LayDanhSach();
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDanhSach.Rows[e.RowIndex];
                txtMaNhaCungCap.Text = row.Cells["MaNCC"].Value.ToString();
                txtTenNhaCungCap.Text = row.Cells["TenNCC"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            DTO_NhaCungCap ncc = new DTO_NhaCungCap(
                txtTenNhaCungCap.Text,
                txtDiaChi.Text,
                txtSoDienThoai.Text);

            if (bll.Them(ncc))
            {
                MessageBox.Show("Thêm thành công");
                dgvDanhSach.DataSource = bll.LayDanhSach();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Thêm thất bại");
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            int ma;
            if (!int.TryParse(txtMaNhaCungCap.Text, out ma))
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp để sửa.");
                return;
            }

            DTO_NhaCungCap ncc = new DTO_NhaCungCap(
                ma,
                txtTenNhaCungCap.Text,
                txtDiaChi.Text,
                txtSoDienThoai.Text);

            if (bll.Sua(ncc))
            {
                MessageBox.Show("Sửa thành công");
                dgvDanhSach.DataSource = bll.LayDanhSach();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Sửa thất bại");
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dgvDanhSach.SelectedRows.Count > 0)
            {
                int ma = Convert.ToInt32(dgvDanhSach.SelectedRows[0].Cells["MaNCC"].Value);

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    if (bll.Xoa(ma))
                    {
                        MessageBox.Show("Xóa thành công");
                        dgvDanhSach.DataSource = bll.LayDanhSach();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa.");
            }
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm()
        {
            txtMaNhaCungCap.Clear();
            txtTenNhaCungCap.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
        }
    }
}
