-- FIX DANH MUC - DUNG TRANSACTION
USE QuanLyQuanAn;
GO

BEGIN TRANSACTION FixDanhMuc;

-- Tam thoi update MaDanhMuc cua MonAn ve NULL (neu co)
ALTER TABLE MonAn NOCHECK CONSTRAINT FK_MonAn_DanhMuc;

-- Xoa danh muc cu
DELETE FROM DanhMuc;

-- Reset IDENTITY
DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

-- Insert moi
INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES
(N'Món Chính', N'#FF6B6B'),
(N'Khai V?', N'#4ECDC4'),
(N'Tráng Mi?ng', N'#FFE66D'),
(N'?? U?ng', N'#95E1D3'),
(N'?n V?t', N'#F38181');

-- Bat lai constraint
ALTER TABLE MonAn CHECK CONSTRAINT FK_MonAn_DanhMuc;

COMMIT TRANSACTION FixDanhMuc;

SELECT MaDanhMuc, TenDanhMuc, MauSac FROM DanhMuc;
GO
