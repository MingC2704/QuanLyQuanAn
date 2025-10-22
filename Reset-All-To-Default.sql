-- =====================================================
-- RESET TAT CA VE TRANG THAI BAN DAU
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'RESET HET DATA VE TRANG THAI BAN DAU';
PRINT N'========================================';
PRINT N'';

BEGIN TRANSACTION ResetAll;

BEGIN TRY
    -- 1. XOA TAT CA CHI TIET HOA DON
    PRINT N'[1] Xoa tat ca chi tiet hoa don...';
    DELETE FROM ChiTietHoaDon;
    PRINT N'    - Da xoa ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' chi tiet';

    -- 2. XOA TAT CA HOA DON
    PRINT N'[2] Xoa tat ca hoa don...';
    DELETE FROM HoaDon;
    PRINT N'    - Da xoa ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' hoa don';

    -- 3. RESET TAT CA BAN VE TRANG THAI TRONG
    PRINT N'[3] Reset tat ca ban ve "Tr?ng"...';
    UPDATE Ban SET 
        TrangThai = N'Tr?ng',
        GioVao = NULL;
    PRINT N'    - Da reset ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' ban';

    -- 4. RESET IDENTITY (Optional - bat dau lai tu 1)
    PRINT N'[4] Reset identity counters...';
    DBCC CHECKIDENT ('HoaDon', RESEED, 0);
    DBCC CHECKIDENT ('ChiTietHoaDon', RESEED, 0);
    PRINT N'    - Da reset identity';

    COMMIT TRANSACTION ResetAll;
    PRINT N'';
    PRINT N'========================================';
    PRINT N'THANH CONG!';
    PRINT N'========================================';
    PRINT N'';
    PRINT N'Da reset tat ca:';
    PRINT N'  - Xoa het hoa don';
    PRINT N'  - Xoa het chi tiet hoa don';
    PRINT N'  - Tat ca ban ve trang thai "Tr?ng"';
    PRINT N'  - Xoa het gio vao';
    PRINT N'========================================';

END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION ResetAll;
    PRINT N'';
    PRINT N'========================================';
    PRINT N'LOI XAY RA!';
    PRINT N'========================================';
    PRINT N'Error: ' + ERROR_MESSAGE();
    PRINT N'========================================';
END CATCH
GO

-- 5. HIEN THI TRANG THAI SAU KHI RESET
PRINT N'';
PRINT N'TRANG THAI SAU KHI RESET:';
PRINT N'';

PRINT N'So ban:';
SELECT COUNT(*) AS TongSoBan FROM Ban;

PRINT N'';
PRINT N'Trang thai cac ban:';
SELECT TrangThai, COUNT(*) AS SoLuong 
FROM Ban 
GROUP BY TrangThai;

PRINT N'';
PRINT N'So hoa don:';
SELECT COUNT(*) AS TongSoHoaDon FROM HoaDon;

PRINT N'';
PRINT N'So chi tiet hoa don:';
SELECT COUNT(*) AS TongSoChiTiet FROM ChiTietHoaDon;

PRINT N'';
PRINT N'========================================';
PRINT N'APP SAN SANG SU DUNG!';
PRINT N'========================================';
GO
