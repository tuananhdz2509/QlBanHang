using System;
using DAL_BooMat;
using DTO_BooMat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DAL_BooMat;

namespace Test
{
    [TestClass]
    public class DAL_DangNhap_MSTest
    {
        private DAL_DangNhap dal;

        [TestInitialize]
        public void Setup()
        {
            dal = DAL_DangNhap.Instance;
        }


        [TestMethod]
        public void KiemTraDangNhap_WrongPassword_ReturnsNull()
        {
            var result = dal.KiemTraDangNhap(1, "sai_mat_khau");
            Assert.IsNull(result);
        }

        // TEST 2: Nhập mã NV không tồn tại
        [TestMethod]
        public void KiemTraDangNhap_NonExistingUser_ReturnsNull()
        {
            var result = dal.KiemTraDangNhap(9999, "123456"); // 9999 chắc chắn không tồn tại
            Assert.IsNull(result);
        }

        // TEST 3: Nhập đúng tài khoản
        [TestMethod]
        public void KiemTraDangNhap_CorrectInput_ReturnsNhanVien()
        {
            // ⚠️ Lưu ý: Trong database của bạn phải có hàng:
            //   MaNV = 1
            //   MatKhau = '123456'
            //   HoTen, VaiTro phải đúng format

            var result = dal.KiemTraDangNhap(1, "123456");

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.MaNV);
            Assert.AreEqual("123456", result.MatKhau);
        }
    }
}
