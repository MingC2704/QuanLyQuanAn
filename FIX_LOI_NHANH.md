# XU LY LOI: CHECK CONSTRAINT TRANG THAI

## VAN DE

Khi ban hang, gap loi:
```
The INSERT statement conflicted with the CHECK constraint 'CHK_HoaDon_TrangThai'
```

## NGUYEN NHAN

Database co ky tu `?` thay vi tieng Viet do:
- Encoding khong dung
- Thieu prefix `N'` truoc chuoi Unicode

## GIAI PHAP - 1 LENH

```cmd
Fix-Database-Encoding.bat
```

## CHI TIET

Xem: [FIX_LOI_CONSTRAINT.md](FIX_LOI_CONSTRAINT.md)

## SAU KHI SUA

1. Rebuild solution
2. Chay lai app
3. Thu ban hang

---

**Thoi gian:** 2 phut
