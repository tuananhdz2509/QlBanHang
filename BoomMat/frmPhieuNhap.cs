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
    public partial class frmPhieuNhap : Form
    {
        private List<DTO_CTPhieuNhap> danhSachChiTiet = new List<DTO_CTPhieuNhap>();
        private BLL_PhieuNhap bll = new BLL_PhieuNhap();
        private BLL_LoadComboBox bllLoad = new BLL_LoadComboBox();
        DataTable dtChiTiet = new DataTable();

        public frmPhieuNhap()
        {
            InitializeComponent();
        }
        private void TaoBangChiTiet()
        {
            dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaSP", typeof(int));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
        }
        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            // Tạo bảng chi tiết phiếu nhập tạm
            dtChiTiet.Columns.Add("MaSP", typeof(int));
            dtChiTiet.Columns.Add("TenSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvDanhSach.DataSource = dtChiTiet;
            LoadComboBox();

            // TODO: Load cboSanPham, cboNhaCungCap, cboNhanVien từ DB
        }
        private void LoadComboBox()
        {
            // Load Sản Phẩm
            cboSanPham.DataSource = bllLoad.GetSanPham();
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";
            cboSanPham.SelectedIndex = -1;

            // Load Nhà Cung Cấp
            cboNhaCungCap.DataSource = bllLoad.GetNhaCungCap();
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";
            cboNhaCungCap.SelectedIndex = -1;

            // Load Nhân Viên
            cboNhanVien.DataSource = bllLoad.GetNhanVien();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.SelectedIndex = -1;
        }
        private void btnThemSanPham_Click(object sender, EventArgs e)
        {

        }
        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataGridViewRow row in dgvDanhSach.Rows)
            {
                tong += Convert.ToDecimal(row.Cells[4].Value);
            }
            labelTongTien.Text = tong.ToString("N0") + " VNĐ";
        }
        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập vào
            if (cboNhanVien.SelectedItem == null || cboNhaCungCap.SelectedItem == null || dgvDanhSach.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên, nhà cung cấp và thêm ít nhất 1 sản phẩm.");
                return;
            }

            // Tạo đối tượng phiếu nhập
            DTO_PhieuNhap pn = new DTO_PhieuNhap(
                dateTimeNgayNhap.Value,
                Convert.ToInt32(cboNhanVien.SelectedValue),
                Convert.ToInt32(cboNhaCungCap.SelectedValue)
            );

            // Lưu phiếu nhập, trả về mã phiếu nhập mới
            int maPN = bll.LuuPhieuNhap(pn);
            if (maPN == 0)
            {
                MessageBox.Show("Lưu phiếu nhập thất bại!");
                return;
            }

            // Lưu danh sách chi tiết phiếu nhập
            bool thanhCong = true;

            foreach (DataGridViewRow row in dgvDanhSach.Rows)
            {
                if (row.IsNewRow) continue; // Bỏ qua dòng trống

                DTO_CTPhieuNhap ct = new DTO_CTPhieuNhap();
                ct.MaPN = maPN;
                ct.MaSP = Convert.ToInt32(row.Cells["MaSP"].Value);
                ct.SoLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                ct.DonGiaNhap = Convert.ToDecimal(row.Cells["DonGia"].Value); // Sửa ở đây

                if (!bll.LuuChiTiet(ct))
                {
                    thanhCong = false;
                    break;
                }
            }

            // Hiển thị kết quả
            if (thanhCong)
            {
                MessageBox.Show("Lưu phiếu nhập thành công!");
                dtChiTiet.Clear(); // Xoá bảng chi tiết để bắt đầu mới
                TinhTongTien();
            }
            else
            {
                MessageBox.Show("Lỗi khi lưu chi tiết phiếu nhập!");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dtChiTiet.Rows.RemoveAt(e.RowIndex);
                CapNhatTongTien();
            }
        }

        private void btnThemSanPham_Click_1(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem == null || string.IsNullOrEmpty(txtSoLuong.Text) || string.IsNullOrEmpty(txtDonGia.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm!");
                return;
            }

            int maSP = Convert.ToInt32((cboSanPham.SelectedItem as DataRowView)["MaSP"]);
            string tenSP = (cboSanPham.SelectedItem as DataRowView)["TenSP"].ToString();
            int soLuong = int.Parse(txtSoLuong.Text);
            decimal donGia = decimal.Parse(txtDonGia.Text);
            decimal thanhTien = soLuong * donGia;

            // Thêm vào DataTable (đúng cách)
            dtChiTiet.Rows.Add(maSP, tenSP, soLuong, donGia, thanhTien);

            CapNhatTongTien(); // cập nhật tổng tiền
        }

        private void btnXoaSanPhamChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvDanhSach.CurrentRow != null)
            {
                int index = dgvDanhSach.CurrentRow.Index;
                dgvDanhSach.Rows.RemoveAt(index);
                danhSachChiTiet.RemoveAt(index);
                TinhTongTien();
            }
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                tong += Convert.ToDecimal(row["ThanhTien"]);
            }
            labelTongTien.Text = tong.ToString("N0") + " đ";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void cboNhaCungCap_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}