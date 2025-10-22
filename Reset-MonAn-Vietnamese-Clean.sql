-- =====================================================
-- XÓA DỮ LIỆU CŨ VÀ THÊM LẠI MÓN ĂN VỚI TIẾNG VIỆT CHUẨN
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'XÓA VÀ TẠO LẠI MÓN ĂN';
PRINT N'========================================';
PRINT N'';

BEGIN TRANSACTION ResetMonAn;

BEGIN TRY
    -- 1. XÓA TẤT CẢ CHI TIẾT HÓA ĐƠN (để tránh lỗi khóa ngoại)
    PRINT N'[1] Xóa chi tiết hóa đơn...';
    DELETE FROM ChiTietHoaDon;
    PRINT N'    - Đã xóa ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' chi tiết';

    -- 2. XÓA TẤT CẢ MÓN ĂN CŨ
    PRINT N'[2] Xóa món ăn cũ...';
    DELETE FROM MonAn;
    PRINT N'    - Đã xóa ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' món ăn cũ';

    -- 3. RESET IDENTITY
    PRINT N'[3] Reset IDENTITY...';
    DBCC CHECKIDENT ('MonAn', RESEED, 0);
    PRINT N'    - Đã reset IDENTITY';

    -- 4. THÊM LẠI 22 MÓN ĂN VỚI TIẾNG VIỆT CHUẨN
    PRINT N'[4] Thêm lại 22 món ăn mới...';
    
    INSERT INTO MonAn (TenMonAn, MaDanhMuc, DonGia, MoTa, TrangThai, HinhAnh) VALUES
    -- Món chính (MaDanhMuc = 1)
    (N'Cơm Gà Xối Mỡ', 1, 45000, N'1 phần cơm + gà', N'Còn', NULL),
    (N'Cơm Sườn Bì Chả', 1, 50000, N'1 phần', N'Còn', NULL),
    (N'Phở Bò Tái', 1, 55000, N'1 tô', N'Còn', NULL),
    (N'Bún Bò Huế', 1, 50000, N'1 tô', N'Còn', NULL),
    (N'Mì Xào Hải Sản', 1, 60000, N'1 dĩa', N'Còn', NULL),
    (N'Lẩu Thái', 1, 200000, N'Lẩu 2-3 người', N'Còn', NULL),
    (N'Bò Lúc Lắc', 1, 120000, N'1 dĩa', N'Còn', NULL),
    
    -- Khai vị (MaDanhMuc = 2)
    (N'Gỏi Cuốn Tôm Thịt', 2, 25000, N'2 cuốn', N'Còn', NULL),
    (N'Nem Rán', 2, 30000, N'5 cái/phần', N'Còn', NULL),
    (N'Salad Trộn', 2, 35000, N'Salad rau củ tươi', N'Còn', NULL),
    
    -- Tráng miệng (MaDanhMuc = 3)
    (N'Bánh Tráng Trộn', 3, 20000, N'1 phần', N'Còn', NULL),
    (N'Chè Thái', 3, 20000, N'1 chén', N'Còn', NULL),
    (N'Kem Chocolate', 3, 25000, N'1 ly', N'Còn', NULL),
    (N'Bánh Flan', 3, 15000, N'1 cái/phần', N'Còn', NULL),
    
    -- Đồ uống (MaDanhMuc = 4)
    (N'Nước Ngọt Coca', 4, 15000, N'Lon 330ml', N'Còn', NULL),
    (N'Trà Đá', 4, 5000, N'1 ly', N'Còn', NULL),
    (N'Cà Phê Sữa Đá', 4, 20000, N'1 ly', N'Còn', NULL),
    (N'Sinh Tố Bơ', 4, 30000, N'1 ly', N'Còn', NULL),
    (N'Nước Chanh Tươi', 4, 15000, N'1 ly', N'Còn', NULL),
    (N'Trà Sữa Trân Châu', 4, 25000, N'1 ly', N'Còn', NULL),
    
    -- Ăn vặt (MaDanhMuc = 5)
    (N'Khoai Tây Chiên', 5, 25000, N'1 phần', N'Còn', NULL),
    (N'Gà Rán', 5, 35000, N'3 miếng', N'Còn', NULL);

    PRINT N'    - Đã thêm ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' món ăn mới';

    COMMIT TRANSACTION ResetMonAn;
    
    PRINT N'';
    PRINT N'========================================';
    PRINT N'THÀNH CÔNG!';
    PRINT N'========================================';
    PRINT N'Đã tạo lại tất cả món ăn với tiếng Việt chuẩn!';
    PRINT N'';

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION ResetMonAn;
    PRINT N'';
    PRINT N'========================================';
    PRINT N'LỖI XẢY RA!';
    PRINT N'========================================';
    PRINT N'Error: ' + ERROR_MESSAGE();
    PRINT N'========================================';
END CATCH
GO

-- 5. HIỂN THỊ KẾT QUẢ
PRINT N'DANH SÁCH MÓN ĂN MỚI:';
PRINT N'';

SELECT 
    MaMonAn AS [Mã],
    TenMonAn AS [Tên Món Ăn],
    MaDanhMuc AS [Mã DM],
    DonGia AS [Đơn Giá],
    MoTa AS [Mô Tả],
    TrangThai AS [Trạng Thái]
FROM MonAn
ORDER BY MaDanhMuc, MaMonAn;

PRINT N'';
PRINT N'TỔNG KẾT:';
SELECT 
    DM.TenDanhMuc AS [Danh Mục],
    COUNT(MA.MaMonAn) AS [Số Lượng Món]
FROM DanhMuc DM
LEFT JOIN MonAn MA ON DM.MaDanhMuc = MA.MaDanhMuc
GROUP BY DM.TenDanhMuc, DM.MaDanhMuc
ORDER BY DM.MaDanhMuc;

PRINT N'';
PRINT N'========================================';
PRINT N'HOÀN THÀNH! Ứng dụng sẵn sàng sử dụng!';
PRINT N'========================================';
GO
