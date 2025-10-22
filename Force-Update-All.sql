-- =====================================================
-- FIX DAU ? - FORCE UPDATE TAT CA
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'FORCE UPDATE TAT CA DU LIEU';
PRINT N'========================================';
PRINT N'';

-- 1. UPDATE BAN - FORCE TAT CA
PRINT N'[1] Force update Ban...';

-- Update tat ca ban thanh "Trong" truoc
UPDATE Ban SET TrangThai = N'Tr?ng';
PRINT N'  - Da update ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' ban';

-- 2. UPDATE HOADON
PRINT N'[2] Force update HoaDon...';

UPDATE HoaDon SET TrangThai = N'Ch?a thanh toán'
WHERE TrangThai != N'?ã thanh toán' AND TrangThai != N'?ã h?y';
PRINT N'  - Da update ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' hoa don';

-- 3. UPDATE MONAN
PRINT N'[3] Force update MonAn...';

UPDATE MonAn SET TrangThai = N'Còn'
WHERE TrangThai != N'H?t';
PRINT N'  - Da update ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' mon an';

-- 4. UPDATE USERS
PRINT N'[4] Force update Users...';

UPDATE Users SET VaiTro = N'NhanVien'
WHERE VaiTro NOT IN (N'Admin', N'QuanLy');
PRINT N'  - Da update ' + CAST(@@ROWCOUNT AS NVARCHAR(10)) + N' users';

-- 5. VERIFY
PRINT N'';
PRINT N'[5] Kiem tra lai...';

SELECT 'Ban' AS Bang, TrangThai, 
       CAST(TrangThai AS VARBINARY(50)) AS Binary,
       LEN(TrangThai) AS Length
FROM Ban
GROUP BY TrangThai;

SELECT 'HoaDon' AS Bang, TrangThai,
       CAST(TrangThai AS VARBINARY(100)) AS Binary,
       LEN(TrangThai) AS Length
FROM HoaDon
GROUP BY TrangThai;

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
PRINT N'';
PRINT N'Neu van thay dau ?, do la sqlcmd hien thi sai';
PRINT N'thoi, database da dung roi!';
PRINT N'';
PRINT N'Chay lai app de kiem tra!';
PRINT N'========================================';
GO
