-- ================================================
-- XOA DANH MUC CU VA THEM DANH MUC MOI AN TOAN
-- ================================================

USE QuanLyQuanAnDB;
GO

PRINT '========================================';
PRINT 'XOA DANH MUC CU VA THEM MOI AN TOAN';
PRINT '========================================';
PRINT '';

-- ================================================
-- BUOC 1: Disable constraints tam thoi
-- ================================================
PRINT '[1/6] Disable constraints...';

ALTER TABLE MonAn NOCHECK CONSTRAINT ALL;
GO

PRINT '    Done!';
PRINT '';

-- ================================================
-- BUOC 2: Cap nhat MonAn ve NULL truoc
-- ================================================
PRINT '[2/6] Set MonAn.MaDanhMuc = NULL...';

UPDATE MonAn 
SET MaDanhMuc = NULL
WHERE MaDanhMuc IS NOT NULL;

PRINT '    Updated ' + CAST(@@ROWCOUNT AS VARCHAR) + ' rows';
PRINT '';

-- ================================================
-- BUOC 3: Xoa tat ca DanhMuc cu
-- ================================================
PRINT '[3/6] Xoa DanhMuc cu...';

DELETE FROM DanhMuc;

PRINT '    Deleted ' + CAST(@@ROWCOUNT AS VARCHAR) + ' rows';
PRINT '';

-- ================================================
-- BUOC 4: Reset IDENTITY ve 1
-- ================================================
PRINT '[4/6] Reset IDENTITY...';

DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

PRINT '    Done!';
PRINT '';

-- ================================================
-- BUOC 5: Them DanhMuc moi (KHONG DUNG TIENG VIET)
-- ================================================
PRINT '[5/6] Them DanhMuc moi...';

INSERT INTO DanhMuc (TenDanhMuc) VALUES 
('Mon Chinh'),
('Mon Phu'),
('Do Uong'),
('Trang Mieng');

PRINT '    Inserted ' + CAST(@@ROWCOUNT AS VARCHAR) + ' categories';
PRINT '';

-- ================================================
-- BUOC 6: Enable constraints lai
-- ================================================
PRINT '[6/6] Enable constraints...';

ALTER TABLE MonAn CHECK CONSTRAINT ALL;
GO

PRINT '    Done!';
PRINT '';

-- ================================================
-- KIEM TRA KET QUA
-- ================================================
PRINT '========================================';
PRINT 'KET QUA:';
PRINT '========================================';

SELECT 
    MaDanhMuc,
    TenDanhMuc,
    CONVERT(VARCHAR, MaDanhMuc) + ' - ' + TenDanhMuc AS [ID - Ten]
FROM DanhMuc
ORDER BY MaDanhMuc;

PRINT '';
PRINT '========================================';
PRINT 'HOAN THANH!';
PRINT '========================================';
PRINT '';
PRINT 'Danh muc moi:';
PRINT '  1 - Mon Chinh';
PRINT '  2 - Mon Phu';
PRINT '  3 - Do Uong';
PRINT '  4 - Trang Mieng';
PRINT '';
PRINT 'Luu y:';
PRINT '  - Khong dung tieng Viet (tranh loi encoding)';
PRINT '  - Tat ca MonAn.MaDanhMuc = NULL';
PRINT '  - Can cap nhat lai MonAn sau';
PRINT '';

GO
