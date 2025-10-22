using System;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO;

namespace QuanLyQuanAn.BUS
{
    /// <summary>
    /// L?p x? lý nghi?p v? User
    /// </summary>
    public class UserBUS
    {
        private static volatile UserBUS instance;
        private static readonly object lockObject = new object();

        public static UserBUS Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new UserBUS();
                        }
                    }
                }
                return instance;
            }
        }

        private UserBUS() { }

        /// <summary>
        /// ??ng nh?p
        /// </summary>
        public User Login(string taiKhoan, string matKhau)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(taiKhoan))
                    throw new Exception("Tài kho?n không ???c ?? tr?ng");

                if (string.IsNullOrWhiteSpace(matKhau))
                    throw new Exception("M?t kh?u không ???c ?? tr?ng");

                User user = UserDAO.Instance.Login(taiKhoan, matKhau);

                if (user == null)
                    throw new Exception("Tài kho?n ho?c m?t kh?u không ?úng");

                if (!user.TrangThai)
                    throw new Exception("Tài kho?n ?ã b? khóa");

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception("L?i nghi?p v? - ??ng nh?p: " + ex.Message);
            }
        }

        /// <summary>
        /// ??ng ký tài kho?n m?i
        /// </summary>
        public bool Register(string taiKhoan, string matKhau, string xacNhanMatKhau, string hoTen, string email, string soDienThoai)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(taiKhoan))
                    throw new Exception("Tài kho?n không ???c ?? tr?ng");

                if (taiKhoan.Length < 3)
                    throw new Exception("Tài kho?n ph?i có ít nh?t 3 ký t?");

                if (string.IsNullOrWhiteSpace(matKhau))
                    throw new Exception("M?t kh?u không ???c ?? tr?ng");

                if (matKhau.Length < 6)
                    throw new Exception("M?t kh?u ph?i có ít nh?t 6 ký t?");

                if (matKhau != xacNhanMatKhau)
                    throw new Exception("M?t kh?u xác nh?n không kh?p");

                // Ki?m tra tài kho?n ?ã t?n t?i
                if (UserDAO.Instance.CheckTaiKhoanExists(taiKhoan))
                    throw new Exception("Tài kho?n ?ã t?n t?i");

                // Validate email (n?u có)
                if (!string.IsNullOrWhiteSpace(email))
                {
                    if (!IsValidEmail(email))
                        throw new Exception("Email không h?p l?");
                }

                // Validate s? ?i?n tho?i (n?u có)
                if (!string.IsNullOrWhiteSpace(soDienThoai))
                {
                    if (!IsValidPhoneNumber(soDienThoai))
                        throw new Exception("S? ?i?n tho?i không h?p l?");
                }

                // T?o user m?i
                User user = new User
                {
                    TaiKhoan = taiKhoan,
                    MatKhau = matKhau,
                    HoTen = hoTen,
                    Email = email,
                    SoDienThoai = soDienThoai,
                    VaiTro = "NhanVien", // M?c ??nh là nhân viên
                    TrangThai = true
                };

                return UserDAO.Instance.Register(user);
            }
            catch (Exception ex)
            {
                throw new Exception("L?i nghi?p v? - ??ng ký: " + ex.Message);
            }
        }

        /// <summary>
        /// ??i m?t kh?u
        /// </summary>
        public bool ChangePassword(int maUser, string matKhauCu, string matKhauMoi, string xacNhanMatKhauMoi)
        {
            try
            {
                // Validate
                if (string.IsNullOrWhiteSpace(matKhauCu))
                    throw new Exception("M?t kh?u c? không ???c ?? tr?ng");

                if (string.IsNullOrWhiteSpace(matKhauMoi))
                    throw new Exception("M?t kh?u m?i không ???c ?? tr?ng");

                if (matKhauMoi.Length < 6)
                    throw new Exception("M?t kh?u m?i ph?i có ít nh?t 6 ký t?");

                if (matKhauMoi != xacNhanMatKhauMoi)
                    throw new Exception("Xác nh?n m?t kh?u m?i không kh?p");

                if (matKhauCu == matKhauMoi)
                    throw new Exception("M?t kh?u m?i ph?i khác m?t kh?u c?");

                return UserDAO.Instance.ChangePassword(maUser, matKhauCu, matKhauMoi);
            }
            catch (Exception ex)
            {
                throw new Exception("L?i nghi?p v? - ??i m?t kh?u: " + ex.Message);
            }
        }

        /// <summary>
        /// Ki?m tra email h?p l?
        /// </summary>
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Ki?m tra s? ?i?n tho?i h?p l? (10 s?, b?t ??u b?ng 0)
        /// </summary>
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            phoneNumber = phoneNumber.Trim();

            if (phoneNumber.Length != 10)
                return false;

            if (!phoneNumber.StartsWith("0"))
                return false;

            foreach (char c in phoneNumber)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }
    }
}
