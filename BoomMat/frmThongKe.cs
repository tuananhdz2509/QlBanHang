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
    public partial class frmThongKe : Form
    {
        BLL_ThongKe bllThongKe = new BLL_ThongKe();
        public frmThongKe()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            // Load danh sách loại
            List<string> danhSachLoai = bllThongKe.LayDanhSachLoai();
            cboLoai.Items.Clear();
            cboLoai.Items.AddRange(danhSachLoai.ToArray());

            // Load danh sách tên sản phẩm (nếu có)
            List<string> danhSachTenSP = bllThongKe.LayDanhSachTenSP();
            cboTenSanPham.Items.Clear();
            cboTenSanPham.Items.AddRange(danhSachTenSP.ToArray());

            // Nếu muốn, có thể chọn mặc định
            if (cboLoai.Items.Count > 0)
                cboLoai.SelectedIndex = 0;

            // Tạo cột cho dgvDanhSach bằng code
            dgvDanhSach.Columns.Clear();
            dgvDanhSach.Columns.Add("TenSP", "Tên Sản Phẩm");
            dgvDanhSach.Columns.Add("TongNhap", "Tổng Nhập");
            dgvDanhSach.Columns.Add("TongXuat", "Tổng Xuất");
            dgvDanhSach.Columns.Add("TonKho", "Tồn Kho");
            dgvDanhSach.Columns.Add("CanhBao", "Cảnh Báo");

            // Tùy chọn: chỉnh tự động co giãn cột
            dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cboTenSanPham.SelectedIndexChanged += cboTenSanPham_SelectedIndexChanged;
        }
        private void cboTenSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tenSP = cboTenSanPham.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(tenSP))
            {
                string loai = bllThongKe.LayLoaiTheoTenSanPham(tenSP);
                cboLoai.SelectedItem = loai;
            }
        }
        private void btnLoc_Click(object sender, EventArgs e)
        {
            string tenSP = cboTenSanPham.Text.Trim();
            string loai = cboLoai.SelectedItem?.ToString() ?? "";
            DateTime? hsd = dateTimeHanSuDung.Checked ? (DateTime?)dateTimeHanSuDung.Value : null;

            List<DTO_ThongKe> list = bllThongKe.LayDuLieuThongKe(tenSP, loai, hsd);
            dgvDanhSach.Rows.Clear();
            foreach (var item in list)
            {
                string canhBao = item.TonKho <= 20 ? "⚠ Sắp hết hạn" : "";
                dgvDanhSach.Rows.Add(item.TenSP, item.TongNhap, item.TongXuat, item.TonKho, canhBao);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng xuất Excel đang được phát triển.");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
