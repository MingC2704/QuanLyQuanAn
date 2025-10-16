using System;
using System.Collections.Generic;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO;

namespace QuanLyQuanAn.BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ Danh Mục
    /// </summary>
    public class DanhMucBUS
    {
        private static volatile DanhMucBUS instance;
        private static readonly object lockObject = new object();

        public static DanhMucBUS Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new DanhMucBUS();
                        }
                    }
                }
                return instance;
            }
        }

        private DanhMucBUS() { }

        /// <summary>
        /// Lấy tất cả danh mục
        /// </summary>
        public List<DanhMuc> GetAll()
        {
            try
            {
                return DanhMucDAO.Instance.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy danh sách danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy danh mục theo mã
        /// </summary>
        public DanhMuc GetByID(int maDanhMuc)
        {
            try
            {
                if (maDanhMuc <= 0)
                    throw new Exception("Mã danh mục không hợp lệ");

                return DanhMucDAO.Instance.GetByID(maDanhMuc);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Thêm danh mục mới
        /// </summary>
        public bool Insert(DanhMuc danhMuc)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(danhMuc.TenDanhMuc))
                    throw new Exception("Tên danh mục không được để trống");

                return DanhMucDAO.Instance.Insert(danhMuc);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Thêm danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật danh mục
        /// </summary>
        public bool Update(DanhMuc danhMuc)
        {
            try
            {
                // Validate
                if (danhMuc.MaDanhMuc <= 0)
                    throw new Exception("Mã danh mục không hợp lệ");

                if (string.IsNullOrWhiteSpace(danhMuc.TenDanhMuc))
                    throw new Exception("Tên danh mục không được để trống");

                return DanhMucDAO.Instance.Update(danhMuc);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Cập nhật danh mục: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa danh mục
        /// </summary>
        public bool Delete(int maDanhMuc)
        {
            try
            {
                if (maDanhMuc <= 0)
                    throw new Exception("Mã danh mục không hợp lệ");

                return DanhMucDAO.Instance.Delete(maDanhMuc);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Xóa danh mục: " + ex.Message);
            }
        }
    }
}
