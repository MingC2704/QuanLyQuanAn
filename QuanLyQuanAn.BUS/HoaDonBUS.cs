using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanAn.DAL.Models;
using QuanLyQuanAn.DAL.DAO;

namespace QuanLyQuanAn.BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ Hóa Đơn
    /// </summary>
    public class HoaDonBUS
    {
        private static volatile HoaDonBUS instance;
        private static readonly object lockObject = new object();

        public static HoaDonBUS Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new HoaDonBUS();
                        }
                    }
                }
                return instance;
            }
        }

        private HoaDonBUS() { }

        /// <summary>
        /// Lấy tất cả hóa đơn
        /// </summary>
        public List<HoaDon> GetAll()
        {
            try
            {
                return HoaDonDAO.Instance.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy danh sách hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy hóa đơn theo mã
        /// </summary>
        public HoaDon GetByID(int maHoaDon)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                return HoaDonDAO.Instance.GetByID(maHoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy hóa đơn chưa thanh toán của bàn
        /// </summary>
        public HoaDon GetUnpaidByTable(int maBan)
        {
            try
            {
                if (maBan <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                return HoaDonDAO.Instance.GetUnpaidByTable(maBan);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy hóa đơn chưa thanh toán: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy chi tiết hóa đơn
        /// </summary>
        public List<ChiTietHoaDon> GetChiTietHoaDon(int maHoaDon)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                return ChiTietHoaDonDAO.Instance.GetByHoaDon(maHoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy chi tiết hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Tạo hóa đơn mới cho bàn
        /// </summary>
        public int TaoHoaDonMoi(int maBan)
        {
            try
            {
                if (maBan <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                // Kiểm tra xem bàn đã có hóa đơn chưa thanh toán chưa
                var hoaDonCu = HoaDonDAO.Instance.GetUnpaidByTable(maBan);
                if (hoaDonCu != null)
                    return hoaDonCu.MaHoaDon; // Trả về hóa đơn cũ

                // Tạo hóa đơn mới
                HoaDon hoaDon = new HoaDon
                {
                    MaBan = maBan,
                    NgayTao = DateTime.Now,
                    TongTien = 0,
                    GiamGia = 0,
                    ThanhTien = 0,
                    TrangThai = "Chưa thanh toán"
                };

                int maHoaDon = HoaDonDAO.Instance.Insert(hoaDon);

                // Cập nhật trạng thái bàn
                if (maHoaDon > 0)
                {
                    BanDAO.Instance.UpdateStatus(maBan, "Có khách", DateTime.Now);
                }

                return maHoaDon;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Tạo hóa đơn mới: " + ex.Message);
            }
        }

        /// <summary>
        /// Thêm món vào hóa đơn
        /// </summary>
        public bool ThemMonVaoHoaDon(int maHoaDon, int maMonAn, int soLuong, string ghiChu = null)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                if (maMonAn <= 0)
                    throw new Exception("Mã món ăn không hợp lệ");

                if (soLuong <= 0)
                    throw new Exception("Số lượng phải lớn hơn 0");

                // Kiểm tra hóa đơn đã thanh toán chưa
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon == null)
                    throw new Exception("Không tìm thấy hóa đơn");
                
                if (hoaDon.TrangThai == "Đã thanh toán")
                    throw new Exception("Không thể thêm món vào hóa đơn đã thanh toán");

                // Lấy thông tin món ăn
                MonAn monAn = MonAnDAO.Instance.GetByID(maMonAn);
                if (monAn == null)
                    throw new Exception("Không tìm thấy món ăn");

                // Kiểm tra trạng thái món ăn
                if (monAn.TrangThai != null && monAn.TrangThai.ToLower() == "hết")
                    throw new Exception($"Món '{monAn.TenMonAn}' hiện đã hết, không thể order");

                // Kiểm tra xem món đã có trong hóa đơn chưa
                var danhSachChiTiet = ChiTietHoaDonDAO.Instance.GetByHoaDon(maHoaDon);
                var chiTietCu = danhSachChiTiet.FirstOrDefault(ct => ct.MaMonAn == maMonAn);

                if (chiTietCu != null)
                {
                    // Cập nhật số lượng
                    chiTietCu.SoLuong += soLuong;
                    chiTietCu.TinhThanhTien();
                    ChiTietHoaDonDAO.Instance.Update(chiTietCu);
                }
                else
                {
                    // Thêm chi tiết mới
                    ChiTietHoaDon chiTiet = new ChiTietHoaDon
                    {
                        MaHoaDon = maHoaDon,
                        MaMonAn = maMonAn,
                        TenMonAn = monAn.TenMonAn,
                        SoLuong = soLuong,
                        DonGia = monAn.DonGia,
                        GhiChu = ghiChu,
                        ThoiGianGoi = DateTime.Now
                    };
                    chiTiet.TinhThanhTien();
                    ChiTietHoaDonDAO.Instance.Insert(chiTiet);
                }

                // Cập nhật tổng tiền hóa đơn
                CapNhatTongTien(maHoaDon);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Thêm món vào hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa món khỏi hóa đơn
        /// </summary>
        public bool XoaMonKhoiHoaDon(int maChiTiet)
        {
            try
            {
                if (maChiTiet <= 0)
                    throw new Exception("Mã chi tiết không hợp lệ");

                // Lấy thông tin chi tiết để biết mã hóa đơn
                var chiTiet = ChiTietHoaDonDAO.Instance.GetByID(maChiTiet);
                if (chiTiet == null)
                    throw new Exception("Không tìm thấy chi tiết hóa đơn");

                int maHoaDon = chiTiet.MaHoaDon;

                // Kiểm tra hóa đơn đã thanh toán chưa
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon != null && hoaDon.TrangThai == "Đã thanh toán")
                    throw new Exception("Không thể xóa món khỏi hóa đơn đã thanh toán");

                // Xóa chi tiết
                bool result = ChiTietHoaDonDAO.Instance.Delete(maChiTiet);

                // Cập nhật tổng tiền
                if (result)
                {
                    CapNhatTongTien(maHoaDon);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Xóa món khỏi hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật số lượng món
        /// </summary>
        public bool CapNhatSoLuong(int maChiTiet, int soLuongMoi)
        {
            try
            {
                if (maChiTiet <= 0)
                    throw new Exception("Mã chi tiết không hợp lệ");

                if (soLuongMoi <= 0)
                    throw new Exception("Số lượng phải lớn hơn 0");

                // Lấy thông tin chi tiết
                var chiTiet = ChiTietHoaDonDAO.Instance.GetByID(maChiTiet);
                if (chiTiet == null)
                    throw new Exception("Không tìm thấy chi tiết hóa đơn");

                int maHoaDon = chiTiet.MaHoaDon;

                // Kiểm tra hóa đơn đã thanh toán chưa
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon != null && hoaDon.TrangThai == "Đã thanh toán")
                    throw new Exception("Không thể cập nhật số lượng cho hóa đơn đã thanh toán");

                // Cập nhật số lượng
                bool result = ChiTietHoaDonDAO.Instance.UpdateSoLuong(maChiTiet, soLuongMoi);

                // Cập nhật tổng tiền
                if (result)
                {
                    CapNhatTongTien(maHoaDon);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Cập nhật số lượng: " + ex.Message);
            }
        }

        /// <summary>
        /// Áp dụng giảm giá
        /// </summary>
        public bool ApDungGiamGia(int maHoaDon, decimal giamGia, bool isPhantTram = false)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                if (giamGia < 0)
                    throw new Exception("Giảm giá không được âm");

                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon == null)
                    throw new Exception("Không tìm thấy hóa đơn");

                if (hoaDon.TrangThai == "Đã thanh toán")
                    throw new Exception("Không thể giảm giá cho hóa đơn đã thanh toán");

                // Validate giảm giá
                if (isPhantTram)
                {
                    if (giamGia > 100)
                        throw new Exception("Giảm giá theo % không được vượt quá 100%");
                    
                    hoaDon.ApDungGiamGiaPhantTram(giamGia);
                }
                else
                {
                    if (giamGia > hoaDon.TongTien)
                        throw new Exception($"Giảm giá ({giamGia:#,##0} VNĐ) không được lớn hơn tổng tiền ({hoaDon.TongTien:#,##0} VNĐ)");
                    
                    hoaDon.ApDungGiamGiaTien(giamGia);
                }

                return HoaDonDAO.Instance.Update(hoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Áp dụng giảm giá: " + ex.Message);
            }
        }

        /// <summary>
        /// Thanh toán hóa đơn
        /// </summary>
        public bool ThanhToan(int maHoaDon, string phuongThucThanhToan)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                if (string.IsNullOrWhiteSpace(phuongThucThanhToan))
                    throw new Exception("Phương thức thanh toán không được để trống");

                // Lấy thông tin hóa đơn
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon == null)
                    throw new Exception("Không tìm thấy hóa đơn");

                // Thanh toán
                bool result = HoaDonDAO.Instance.ThanhToan(maHoaDon, phuongThucThanhToan);

                // Cập nhật trạng thái bàn về trống
                if (result)
                {
                    BanDAO.Instance.UpdateStatus(hoaDon.MaBan, "Trống", null);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Thanh toán hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Thanh toán hóa đơn với giảm giá
        /// </summary>
        public bool ThanhToanHoaDon(int maHoaDon, decimal giamGia, string phuongThucThanhToan)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                if (giamGia < 0)
                    throw new Exception("Giảm giá không được âm");

                if (string.IsNullOrWhiteSpace(phuongThucThanhToan))
                    throw new Exception("Phương thức thanh toán không được để trống");

                // Áp dụng giảm giá nếu có
                if (giamGia > 0)
                {
                    ApDungGiamGia(maHoaDon, giamGia, false);
                }

                // Thanh toán
                return ThanhToan(maHoaDon, phuongThucThanhToan);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Thanh toán hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy hóa đơn theo ngày
        /// </summary>
        public List<HoaDon> GetByDate(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                return HoaDonDAO.Instance.GetByDate(tuNgay, denNgay);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Lấy hóa đơn theo ngày: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật bàn cho hóa đơn (chuyển bàn)
        /// </summary>
        public bool CapNhatBan(int maHoaDon, int maBanMoi)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                if (maBanMoi <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                // Lấy hóa đơn
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon == null)
                    throw new Exception("Không tìm thấy hóa đơn");

                if (hoaDon.TrangThai == "Đã thanh toán")
                    throw new Exception("Không thể chuyển bàn cho hóa đơn đã thanh toán");

                // Cập nhật bàn
                hoaDon.MaBan = maBanMoi;
                return HoaDonDAO.Instance.Update(hoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Cập nhật bàn: " + ex.Message);
            }
        }

        /// <summary>
        /// Gộp đơn - Gộp hóa đơn nguồn vào hóa đơn đích
        /// </summary>
        public bool GopDon(int maHoaDonNguon, int maHoaDonDich)
        {
            try
            {
                if (maHoaDonNguon <= 0 || maHoaDonDich <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                if (maHoaDonNguon == maHoaDonDich)
                    throw new Exception("Không thể gộp cùng 1 hóa đơn");

                // Lấy chi tiết hóa đơn nguồn
                var chiTietNguon = ChiTietHoaDonDAO.Instance.GetByHoaDon(maHoaDonNguon);
                
                if (chiTietNguon == null || chiTietNguon.Count == 0)
                    throw new Exception("Hóa đơn nguồn không có món");

                // Chuyển tất cả món sang hóa đơn đích
                foreach (var chiTiet in chiTietNguon)
                {
                    // Kiểm tra món đã có trong hóa đơn đích chưa
                    var chiTietDich = ChiTietHoaDonDAO.Instance.GetByHoaDon(maHoaDonDich);
                    var monTrung = chiTietDich.FirstOrDefault(ct => ct.MaMonAn == chiTiet.MaMonAn);

                    if (monTrung != null)
                    {
                        // Cộng số lượng
                        monTrung.SoLuong += chiTiet.SoLuong;
                        monTrung.TinhThanhTien();
                        ChiTietHoaDonDAO.Instance.Update(monTrung);
                    }
                    else
                    {
                        // Thêm mới
                        chiTiet.MaHoaDon = maHoaDonDich;
                        chiTiet.MaChiTiet = 0; // Reset để insert
                        ChiTietHoaDonDAO.Instance.Insert(chiTiet);
                    }
                }

                // Xóa hóa đơn nguồn
                HoaDonDAO.Instance.Delete(maHoaDonNguon);

                // Cập nhật tổng tiền hóa đơn đích
                CapNhatTongTien(maHoaDonDich);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Gộp đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Tách món - Tách một số lượng món sang bàn khác
        /// </summary>
        public bool TachMon(int maChiTiet, int banDich, int soLuongTach)
        {
            try
            {
                if (maChiTiet <= 0)
                    throw new Exception("Mã chi tiết không hợp lệ");

                if (banDich <= 0)
                    throw new Exception("Mã bàn không hợp lệ");

                if (soLuongTach <= 0)
                    throw new Exception("Số lượng tách phải lớn hơn 0");

                // Lấy chi tiết món
                var chiTiet = ChiTietHoaDonDAO.Instance.GetByID(maChiTiet);
                if (chiTiet == null)
                    throw new Exception("Không tìm thấy món");

                if (soLuongTach >= chiTiet.SoLuong)
                    throw new Exception("Số lượng tách phải nhỏ hơn số lượng hiện có");

                // Tìm hoặc tạo hóa đơn cho bàn đích
                var hoaDonDich = HoaDonDAO.Instance.GetUnpaidByTable(banDich);
                
                if (hoaDonDich == null)
                {
                    // Tạo hóa đơn mới cho bàn đích
                    int maHoaDonMoi = TaoHoaDonMoi(banDich);
                    hoaDonDich = HoaDonDAO.Instance.GetByID(maHoaDonMoi);
                }

                // Giảm số lượng món gốc
                chiTiet.SoLuong -= soLuongTach;
                chiTiet.TinhThanhTien();
                ChiTietHoaDonDAO.Instance.Update(chiTiet);

                // Thêm món vào hóa đơn đích
                ThemMonVaoHoaDon(hoaDonDich.MaHoaDon, chiTiet.MaMonAn, soLuongTach, chiTiet.GhiChu);

                // Cập nhật tổng tiền cả 2 hóa đơn
                CapNhatTongTien(chiTiet.MaHoaDon);
                CapNhatTongTien(hoaDonDich.MaHoaDon);

                // Cập nhật trạng thái bàn đích
                BanDAO.Instance.UpdateStatus(banDich, "Có khách", DateTime.Now);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Tách món: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa hóa đơn (dùng cho hóa đơn trống hoặc đã thanh toán)
        /// </summary>
        public bool XoaHoaDon(int maHoaDon)
        {
            try
            {
                if (maHoaDon <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ");

                // Lấy hóa đơn
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon == null)
                    return false;

                // ✅ CHỈ cho phép xóa hóa đơn đã thanh toán hoặc chưa có món
                var chiTiets = ChiTietHoaDonDAO.Instance.GetByHoaDon(maHoaDon);
                
                bool coTheXoa = hoaDon.TrangThai == "Đã thanh toán" || 
                               (chiTiets == null || chiTiets.Count == 0);

                if (!coTheXoa)
                    throw new Exception("Chỉ có thể xóa hóa đơn đã thanh toán hoặc chưa có món");

                // Xóa chi tiết hóa đơn trước (nếu có)
                if (chiTiets != null && chiTiets.Count > 0)
                {
                    ChiTietHoaDonDAO.Instance.DeleteByHoaDon(maHoaDon);
                }

                // Xóa hóa đơn
                return HoaDonDAO.Instance.Delete(maHoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi nghiệp vụ - Xóa hóa đơn: " + ex.Message);
            }
        }

        /// <summary>
        /// Cập nhật tổng tiền hóa đơn
        /// </summary>
        private void CapNhatTongTien(int maHoaDon)
        {
            try
            {
                var hoaDon = HoaDonDAO.Instance.GetByID(maHoaDon);
                if (hoaDon == null) return;

                var chiTiets = ChiTietHoaDonDAO.Instance.GetByHoaDon(maHoaDon);
                decimal tongTien = chiTiets.Sum(ct => ct.ThanhTien);

                hoaDon.TongTien = tongTien;
                hoaDon.ThanhTien = tongTien - hoaDon.GiamGia;

                HoaDonDAO.Instance.Update(hoaDon);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật tổng tiền: " + ex.Message);
            }
        }
    }
}
