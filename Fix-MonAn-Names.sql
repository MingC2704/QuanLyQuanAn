-- FIX TIENG VIET MON AN - TUNG MON
USE QuanLyQuanAn;
GO

UPDATE MonAn SET TenMonAn = N'G?i Cu?n Tôm Th?t' WHERE MaMonAn = 1;
UPDATE MonAn SET TenMonAn = N'Nem Rán' WHERE MaMonAn = 2;
UPDATE MonAn SET TenMonAn = N'Salad Tr?n' WHERE MaMonAn = 3;
UPDATE MonAn SET TenMonAn = N'C?m Gà X?i M?' WHERE MaMonAn = 4;
UPDATE MonAn SET TenMonAn = N'C?m S??n Bì Ch?' WHERE MaMonAn = 5;
UPDATE MonAn SET TenMonAn = N'Ph? Bò Tái' WHERE MaMonAn = 6;
UPDATE MonAn SET TenMonAn = N'Bún Bò Hu?' WHERE MaMonAn = 7;
UPDATE MonAn SET TenMonAn = N'Mì Xào H?i S?n' WHERE MaMonAn = 8;
UPDATE MonAn SET TenMonAn = N'L?u Thái' WHERE MaMonAn = 9;
UPDATE MonAn SET TenMonAn = N'Bò Lúc L?c' WHERE MaMonAn = 10;
UPDATE MonAn SET TenMonAn = N'Khoai Tây Chiên' WHERE MaMonAn = 11;
UPDATE MonAn SET TenMonAn = N'Gà Rán' WHERE MaMonAn = 12;
UPDATE MonAn SET TenMonAn = N'Bánh Tr?ng Tr?n' WHERE MaMonAn = 13;
UPDATE MonAn SET TenMonAn = N'N??c Ng?t Coca' WHERE MaMonAn = 14;
UPDATE MonAn SET TenMonAn = N'Trà ?á' WHERE MaMonAn = 15;
UPDATE MonAn SET TenMonAn = N'Cà Phê S?a ?á' WHERE MaMonAn = 16;
UPDATE MonAn SET TenMonAn = N'Sinh T? B?' WHERE MaMonAn = 17;
UPDATE MonAn SET TenMonAn = N'N??c Chanh T??i' WHERE MaMonAn = 18;
UPDATE MonAn SET TenMonAn = N'Trà S?a Trân Châu' WHERE MaMonAn = 19;
UPDATE MonAn SET TenMonAn = N'Chè Thái' WHERE MaMonAn = 20;
UPDATE MonAn SET TenMonAn = N'Kem Chocolate' WHERE MaMonAn = 21;
UPDATE MonAn SET TenMonAn = N'Bánh Flan' WHERE MaMonAn = 22;

PRINT N'Da update 22 mon an!';

SELECT MaMonAn, TenMonAn FROM MonAn ORDER BY MaMonAn;
GO
