using System;
using System.Collections.Generic;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO;

namespace QuanLyQuanAn.BUS
{
    /// <summary>
    /// Business Logic cho Món Ăn
    /// </summary>
    public class MonAnBUS
    {
        private static volatile MonAnBUS instance;
        private static readonly object lockObject = new object();

        public static MonAnBUS Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new MonAnBUS();
                        }
                    }
                }
                return instance;
            }
        }

        private MonAnBUS() { }

        /// <summary>
        /// Lấy tất cả món ăn
        /// </summary>
        public List<MonAn> GetAllMonAn()
        {
            try
            {
                return MonAnDAO.Instance.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy danh sách món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy món ăn theo danh mục
        /// </summary>
        public List<MonAn> GetMonAnByDanhMuc(int maDanhMuc)
        {
            try
            {
                if (maDanhMuc <= 0)
                    throw new Exception("Mã danh mục không hợp lệ");

                return MonAnDAO.Instance.GetByCategory(maDanhMuc);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy món ăn theo danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy thông tin món ăn theo mã
        /// </summary>
        public MonAn GetMonAnById(int maMonAn)
        {
            try
            {
                if (maMonAn <= 0)
                    throw new Exception("Mã món ăn không hợp lệ");

                return MonAnDAO.Instance.GetByID(maMonAn);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Tìm kiếm món ăn theo tên
        /// </summary>
        public List<MonAn> SearchMonAn(string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return GetAllMonAn();

                return MonAnDAO.Instance.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Tìm kiếm món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Thêm món ăn mới
        /// </summary>
        public bool ThemMonAn(MonAn monAn)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(monAn.TenMonAn))
                    throw new Exception("Tên món ăn không được để trống");

                if (monAn.MaDanhMuc <= 0)
                    throw new Exception("Danh mục không hợp lệ");

                if (monAn.DonGia < 0)
                    throw new Exception("Đơn giá không được âm");

                return MonAnDAO.Instance.Insert(monAn);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Thêm món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật thông tin món ăn
        /// </summary>
        public bool UpdateMonAn(MonAn monAn)
        {
            try
            {
                // Validate
                if (monAn.MaMonAn <= 0)
                    throw new Exception("Mã món ăn không hợp lệ");

                if (string.IsNullOrWhiteSpace(monAn.TenMonAn))
                    throw new Exception("Tên món ăn không được để trống");

                if (monAn.MaDanhMuc <= 0)
                    throw new Exception("Danh mục không hợp lệ");

                if (monAn.DonGia < 0)
                    throw new Exception("Đơn giá không được âm");

                return MonAnDAO.Instance.Update(monAn);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Cập nhật món ăn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa món ăn (chuyển trạng thái thành không hoạt động)
        /// </summary>
        public bool XoaMonAn(int maMonAn)
        {
            try
            {
                if (maMonAn <= 0)
                    throw new Exception("Mã món ăn không hợp lệ");

                return MonAnDAO.Instance.Delete(maMonAn);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Xóa món ăn: " + ex.Message);
            }
        }
    }
}
