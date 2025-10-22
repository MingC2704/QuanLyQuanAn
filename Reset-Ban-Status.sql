-- =====================================================
-- SCRIPT RESET TRANG THAI BAN VE TRONG
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'RESET TRANG THAI BAN';
PRINT N'========================================';
GO

-- Kiem tra trang thai hien tai
PRINT N'';
PRINT N'[1] Trang thai ban hien tai:';
SELECT 
    MaBan,
    TenBan,
    TrangThai,
    SoChoNgoi,
    ViTri
FROM Ban
ORDER BY MaBan;
GO

-- Reset tat ca ban ve trang thai "Trong"
PRINT N'';
PRINT N'[2] Dang reset trang thai ban...';

UPDATE Ban 
SET TrangThai = N'Tr?ng',
    GioVao = NULL
WHERE TrangThai != N'Tr?ng';

DECLARE @SoBanReset INT = @@ROWCOUNT;

PRINT N'  - Da reset ' + CAST(@SoBanReset AS NVARCHAR(10)) + N' ban ve trang thai Trong';
GO

-- Cap nhat hoa don chua thanh toan thanh Da huy
PRINT N'';
PRINT N'[3] Cap nhat hoa don chua thanh toan thanh Da huy...';

UPDATE HoaDon
SET TrangThai = N'?ã h?y',
    GhiChu = ISNULL(GhiChu, '') + N' [H?y do reset ban]'
WHERE TrangThai = N'Ch?a thanh toán';

DECLARE @SoHoaDonHuy INT = @@ROWCOUNT;

PRINT N'  - Da huy ' + CAST(@SoHoaDonHuy AS NVARCHAR(10)) + N' hoa don';
GO

-- Kiem tra ket qua
PRINT N'';
PRINT N'[4] Trang thai ban sau khi reset:';
SELECT 
    TrangThai,
    COUNT(*) AS SoBan
FROM Ban
GROUP BY TrangThai;
GO

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
PRINT N'';
PRINT N'TAT CA BAN DA DUOC RESET VE TRANG THAI "Trong"';
PRINT N'Ban co the su dung chuc nang ban hang binh thuong';
PRINT N'';
GO
