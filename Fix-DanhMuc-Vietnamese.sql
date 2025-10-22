-- =====================================================
-- SUA LOI TIENG VIET - DANH MUC MON AN
-- =====================================================

USE QuanLyQuanAn;
GO

PRINT N'========================================';
PRINT N'SUA TIENG VIET - DANH MUC';
PRINT N'========================================';
PRINT N'';

-- Xoa va tao lai danh muc
DELETE FROM DanhMuc;
DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

INSERT INTO DanhMuc (TenDanhMuc, MauSac) VALUES
(N'Món Chính', N'#FF6B6B'),
(N'Khai V?', N'#4ECDC4'),
(N'Tráng Mi?ng', N'#FFE66D'),
(N'?? U?ng', N'#95E1D3'),
(N'?n V?t', N'#F38181');

PRINT N'Da sua 5 danh muc!';
PRINT N'';

SELECT MaDanhMuc, TenDanhMuc, MauSac 
FROM DanhMuc 
ORDER BY MaDanhMuc;

PRINT N'';
PRINT N'========================================';
PRINT N'HOAN THANH!';
PRINT N'========================================';
GO
