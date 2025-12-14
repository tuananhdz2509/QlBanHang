using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_BooMat;
using DTO_BooMat;

namespace BoomMat
{
    public partial class frmPhieuXuat : Form
    {
        BLL_PhieuXuat bllPX = new BLL_PhieuXuat();
        DataTable dtChiTiet = new DataTable();
        public frmPhieuXuat()
        {
            InitializeComponent();
        }

        private void frmPhieuXuat_Load(object sender, EventArgs e)
        {
            dtChiTiet.Columns.Add("MaSP", typeof(int));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGiaXuat", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGiaXuat");
            dgvDanhSach.DataSource = dtChiTiet;


            LoadNhanVien();
            LoadSanPham();
        }
        private void LoadNhanVien()
        {
            // Giả sử DAL có hàm lấy danh sách nhân viên
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaNV, HoTen FROM NHANVIEN", "Data Source=DESKTOP-1AMUHDB\\THAIHOANG;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;");
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboNhanVien.DataSource = dt;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
        }

        private void LoadSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaSP, TenSP FROM SANPHAM", "Data Source=DESKTOP-1AMUHDB\\THAIHOANG;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;");
            DataTable dt = new DataTable();
            da.Fill(dt);
            cboSanPham.DataSource = dt;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";
        }
        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm sản phẩm trước khi lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNoiNhan.Text))
            {
                MessageBox.Show("Vui lòng nhập nơi nhận!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTO_PhieuXuat px = new DTO_PhieuXuat(
                dateTimeNgayXuat.Value,
                Convert.ToInt32(cboNhanVien.SelectedValue),
                txtNoiNhan.Text.Trim()
            );

            int maPX = bllPX.LuuPhieuXuat(px);

            foreach (DataRow row in dtChiTiet.Rows)
            {
                DTO_CTPhieuXuat ct = new DTO_CTPhieuXuat(
                    maPX,
                    Convert.ToInt32(row["MaSP"]),
                    Convert.ToInt32(row["SoLuong"]),
                    Convert.ToDecimal(row["DonGiaXuat"])
                );
                bllPX.LuuCT_PhieuXuat(ct);
            }

            MessageBox.Show("Lưu phiếu xuất thành công!");
            dtChiTiet.Clear();
            CapNhatTongTien();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra có dòng nào đang được chọn không
            if (dgvDanhSach.CurrentRow != null && dgvDanhSach.CurrentRow.Index >= 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này khỏi phiếu xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    dgvDanhSach.Rows.RemoveAt(dgvDanhSach.CurrentRow.Index);
                    CapNhatTongTien();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dtChiTiet.Rows.RemoveAt(e.RowIndex);
                CapNhatTongTien();
            }
        }

        private void btnThemSanPham_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (số nguyên dương).");
                txtSoLuong.Focus();
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Vui lòng nhập đơn giá hợp lệ (số dương).");
                txtDonGia.Focus();
                return;
            }

            int maSP = Convert.ToInt32(cboSanPham.SelectedValue);
            string tenSP = cboSanPham.Text;

            // Thêm vào datatable
            dtChiTiet.Rows.Add(maSP, tenSP, soLuong, donGia);
            CapNhatTongTien();

            // Xoá các ô nhập lại
            txtSoLuong.Clear();
            txtDonGia.Clear();
        }


        private void CapNhatTongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow row in dgvDanhSach.Rows)
            {
                if (row.Cells["SoLuong"].Value != null && row.Cells["DonGiaXuat"].Value != null)
                {
                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["DonGiaXuat"].Value);
                    tongTien += soLuong * donGia;
                }
            }

            labelTongTien.Text = $"Tổng tiền: {tongTien:N0} VND";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void z_Enter(object sender, EventArgs e)
        {

        }
    }
}
