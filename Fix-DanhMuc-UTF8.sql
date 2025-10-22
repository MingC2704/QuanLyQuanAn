USE QuanLyQuanAn;
GO

-- Disable constraint
ALTER TABLE MonAn NOCHECK CONSTRAINT FK_MonAn_DanhMuc;

-- Clear old data
DELETE FROM DanhMuc;
DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

-- Insert with explicit Unicode
SET NOCOUNT ON;

INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES (N'Món Chính', N'#FF6B6B');
INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES (N'Khai V?', N'#4ECDC4');
INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES (N'Tráng Mi?ng', N'#FFE66D');
INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES (N'?? U?ng', N'#95E1D3');
INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES (N'?n V?t', N'#F38181');

-- Enable constraint
ALTER TABLE MonAn CHECK CONSTRAINT FK_MonAn_DanhMuc;

PRINT N'Done!';

SELECT MaDanhMuc, TenDanhMuc, MauSac, 
       CAST(TenDanhMuc AS VARBINARY(50)) AS Binary_Check
FROM DanhMuc 
ORDER BY MaDanhMuc;
GO
