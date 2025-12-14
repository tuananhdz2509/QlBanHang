using DAL_BooMat;
using DTO_BooMat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Test
{
    [TestClass]
    public class DAL_NhaCungCap_Test
    {
        private DAL_NhaCungCap dal;


    [TestInitialize]
        public void Setup()
        {
            dal = new DAL_NhaCungCap();
        }

        // Test 1: Thêm NCC thành công
        [TestMethod]
        public void Test1_ThemNCC_ValidInput_ReturnsTrue()
        {
            var ncc = new DTO_NhaCungCap("NCC Test", "123 Test", "0123456789");

            bool result = dal.Them(ncc);

            Assert.IsTrue(result, "Thêm nhà cung cấp phải trả về TRUE");
        }

        // Test 2: Sửa NCC thành công
        [TestMethod]
        public void Test2_SuaNCC_ValidInput_ReturnsTrue()
        {
            // Thêm trước để có mã NCC
            var ncc = new DTO_NhaCungCap("NCC Update", "Address A", "0909999999");
            dal.Them(ncc);

            // LấyId vừa insert (tạm thời, dựa trên max MaNCC)
            var dt = dal.LayDanhSach();
            int lastID = Convert.ToInt32(dt.Rows[dt.Rows.Count - 1]["MaNCC"]);

            var updated = new DTO_NhaCungCap(lastID, "NCC Updated OK", "Address B", "0111111111");

            bool result = dal.Sua(updated);

            Assert.IsTrue(result, "Sửa nhà cung cấp phải trả về TRUE");
        }

        // Test 3: Xóa NCC thành công
        [TestMethod]
        public void Test3_XoaNCC_ValidInput_ReturnsTrue()
        {
            // Thêm trước 1 NCC để xóa
            var ncc = new DTO_NhaCungCap("NCC Delete", "Address X", "0999999999");
            dal.Them(ncc);

            // Lấy ID vừa thêm
            var dt = dal.LayDanhSach();
            int lastID = Convert.ToInt32(dt.Rows[dt.Rows.Count - 1]["MaNCC"]);

            bool result = dal.Xoa(lastID);

            Assert.IsTrue(result, "Xóa nhà cung cấp phải trả về TRUE");
        }
    }

}
