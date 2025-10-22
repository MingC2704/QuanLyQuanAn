-- ================================================
-- XÓA DANH MỤC CŨ VÀ THÊM DANH MỤC MỚI (UTF-8, CÓ KIỂM TRA)
-- ================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'XÓA DANH MỤC CŨ VÀ THÊM MỚI (UTF-8)';
PRINT N'========================================';
PRINT N'';

-- ================================================
-- KIỂM TRA SỰ TỒN TẠI CỦA BẢNG
-- ================================================
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE name = N'MonAn' AND type = 'U')
BEGIN
    PRINT N'LỖI: Bảng [MonAn] không tồn tại trong cơ sở dữ liệu này!';
    RETURN;
END;

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE name = N'DanhMuc' AND type = 'U')
BEGIN
    PRINT N'LỖI: Bảng [DanhMuc] không tồn tại trong cơ sở dữ liệu này!';
    RETURN;
END;

PRINT N'→ Đã xác nhận có bảng MonAn và DanhMuc.';
PRINT N'';

-- ================================================
-- BƯỚC 1: TẠM TẮT RÀNG BUỘC KHÓA NGOẠI
-- ================================================
PRINT N'[1/6] Tắt ràng buộc khóa ngoại...';

ALTER TABLE MonAn NOCHECK CONSTRAINT ALL;

PRINT N'    → Đã tắt ràng buộc.';
PRINT N'';

-- ================================================
-- BƯỚC 2: CẬP NHẬT MonAn.MaDanhMuc = NULL
-- ================================================
PRINT N'[2/6] Đặt MonAn.MaDanhMuc = NULL...';

UPDATE MonAn 
SET MaDanhMuc = NULL
WHERE MaDanhMuc IS NOT NULL;

PRINT N'    → Đã cập nhật ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' dòng.';
PRINT N'';

-- ================================================
-- BƯỚC 3: XÓA DanhMuc CŨ
-- ================================================
PRINT N'[3/6] Xóa danh mục cũ...';

DELETE FROM DanhMuc;

PRINT N'    → Đã xóa ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' danh mục.';
PRINT N'';

-- ================================================
-- BƯỚC 4: RESET IDENTITY
-- ================================================
PRINT N'[4/6] Reset IDENTITY...';

DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

PRINT N'    → Đã reset IDENTITY.';
PRINT N'';

-- ================================================
-- BƯỚC 5: THÊM DANH MỤC MỚI (UTF-8)
-- ================================================
PRINT N'[5/6] Thêm danh mục mới...';

INSERT INTO DanhMuc (TenDanhMuc) VALUES
(N'Món Chính'),
(N'Món Phụ'),
(N'Đồ Uống'),
(N'Tráng Miệng'),
(N'Ăn Vặt');

PRINT N'    → Đã thêm ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' danh mục mới.';
PRINT N'';

-- ================================================
-- BƯỚC 6: BẬT LẠI RÀNG BUỘC
-- ================================================
PRINT N'[6/6] Bật lại ràng buộc...';

ALTER TABLE MonAn CHECK CONSTRAINT ALL;

PRINT N'    → Đã bật lại ràng buộc.';
PRINT N'';

-- ================================================
-- KIỂM TRA KẾT QUẢ
-- ================================================
PRINT N'========================================';
PRINT N'KẾT QUẢ:';
PRINT N'========================================';

SELECT 
    MaDanhMuc,
    TenDanhMuc,
    CONVERT(NVARCHAR(10), MaDanhMuc) + N' - ' + TenDanhMuc AS [Mã - Tên],
    LEN(TenDanhMuc) AS [Độ dài],
    DATALENGTH(TenDanhMuc) AS [Số byte]
FROM DanhMuc
ORDER BY MaDanhMuc;

PRINT N'';
PRINT N'========================================';
PRINT N'HOÀN THÀNH!';
PRINT N'========================================';
PRINT N'';
PRINT N'Danh mục mới (Tiếng Việt chuẩn):';
PRINT N'  1 - Món Chính';
PRINT N'  2 - Món Phụ';
PRINT N'  3 - Đồ Uống';
PRINT N'  4 - Tráng Miệng';
PRINT N'  5 - Ăn Vặt';
PRINT N'';
PRINT N'Lưu ý:';
PRINT N'  • Dùng N''...'' để lưu Unicode.';
PRINT N'  • Cột TenDanhMuc phải là NVARCHAR.';
PRINT N'  • Tạm thời tất cả MonAn.MaDanhMuc = NULL.';
PRINT N'  • Cần cập nhật lại MonAn sau khi hoàn tất.';
PRINT N'';

GO
