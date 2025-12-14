using DAL_BooMat;
using DTO_BooMat;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Test
{
    [TestClass]
    public class DAL_PhieuXuat_Simple_Test
    {
        private DAL_PhieuXuat dal;

    [TestInitialize]
        public void Setup()
        {
            dal = new DAL_PhieuXuat();
        }

        // Test 1: Thêm phiếu xuất thành công
        [TestMethod]
        public void Test1_ThemPhieuXuat_ValidInput_ReturnsNewMaPX()
        {
            // Arrange
            var px = new DTO_PhieuXuat(DateTime.Now, 1, "Cửa hàng ABC");

            // Act
            int maPX = dal.ThemPhieuXuat(px);

            // Assert
            Assert.IsTrue(maPX > 0, "Mã phiếu xuất mới phải lớn hơn 0");
        }

        // Test 2: Thêm chi tiết phiếu xuất thành công
        [TestMethod]
        public void Test2_ThemCT_PhieuXuat_ValidInput_ExecutesWithoutError()
        {
            // Arrange
            var px = new DTO_PhieuXuat(DateTime.Now, 1, "Kho A");
            int maPX = dal.ThemPhieuXuat(px);

            var ct = new DTO_CTPhieuXuat(maPX, 1, 5, 10000);


            // Act + Assert
            dal.ThemCT_PhieuXuat(ct);

            // Không exception nghĩa là pass
            Assert.IsTrue(true);
        }

        // Test 3: Test tích hợp – tạo phiếu xuất + 2 chi tiết
        [TestMethod]
        public void Test3_Integration_CreateFullPhieuXuat()
        {
            // Arrange
            var px = new DTO_PhieuXuat(DateTime.Now, 2, "Integration Test");

            // Act
            int maPX = dal.ThemPhieuXuat(px);

            var ct1 = new DTO_CTPhieuXuat(maPX, 1, 3, 15000);
            var ct2 = new DTO_CTPhieuXuat(maPX, 2, 2, 20000);

            dal.ThemCT_PhieuXuat(ct1);
            dal.ThemCT_PhieuXuat(ct2);

            // Assert
            Assert.IsTrue(true, "Tạo phiếu xuất + chi tiết thành công");
        }
    }


}
