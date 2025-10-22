-- XOA VA TAO LAI MON AN VOI TIENG VIET DUNG
USE QuanLyQuanAn;
GO

PRINT N'Xoa va tao lai mon an...';

-- Xoa tat ca mon an (neu co constraint, se bao loi - OK)
DELETE FROM ChiTietHoaDon;
DELETE FROM MonAn;

-- Reset IDENTITY
DBCC CHECKIDENT ('MonAn', RESEED, 0);

-- INSERT lai voi tieng Viet dung
INSERT INTO MonAn (TenMonAn, MaDanhMuc, DonGia, MoTa, TrangThai) VALUES
(N'G?i Cu?n Tôm Th?t', 2, 25000, N'2 cu?n', N'Còn'),
(N'Nem Rán', 2, 30000, N'5 cái/ph?n', N'Còn'),
(N'Salad Tr?n', 2, 35000, N'Salad rau c? t??i', N'Còn'),
(N'C?m Gà X?i M?', 1, 45000, N'1 ph?n c?m + gà', N'Còn'),
(N'C?m S??n Bì Ch?', 1, 50000, N'1 ph?n', N'Còn'),
(N'Ph? Bò Tái', 1, 55000, N'1 tô', N'Còn'),
(N'Bún Bò Hu?', 1, 50000, N'1 tô', N'Còn'),
(N'Mì Xào H?i S?n', 1, 60000, N'1 ??a', N'Còn'),
(N'L?u Thái', 1, 200000, N'L?u 2-3 ng??i', N'Còn'),
(N'Bò Lúc L?c', 1, 120000, N'1 ??a', N'Còn'),
(N'Khoai Tây Chiên', 5, 25000, N'1 ph?n', N'Còn'),
(N'Gà Rán', 5, 35000, N'3 mi?ng', N'Còn'),
(N'Bánh Tr?ng Tr?n', 3, 20000, N'1 ph?n', N'Còn'),
(N'N??c Ng?t Coca', 4, 15000, N'Lon 330ml', N'Còn'),
(N'Trà ?á', 4, 5000, N'1 ly', N'Còn'),
(N'Cà Phê S?a ?á', 4, 20000, N'1 ly', N'Còn'),
(N'Sinh T? B?', 4, 30000, N'1 ly', N'Còn'),
(N'N??c Chanh T??i', 4, 15000, N'1 ly', N'Còn'),
(N'Trà S?a Trân Châu', 4, 25000, N'1 ly', N'Còn'),
(N'Chè Thái', 3, 20000, N'1 chén', N'Còn'),
(N'Kem Chocolate', 3, 25000, N'1 ly', N'Còn'),
(N'Bánh Flan', 3, 15000, N'1 cái/ph?n', N'Còn');

PRINT N'Da tao lai 22 mon an!';
PRINT N'';

SELECT MaMonAn, TenMonAn, DonGia, MoTa, TrangThai 
FROM MonAn 
ORDER BY MaMonAn;
GO
