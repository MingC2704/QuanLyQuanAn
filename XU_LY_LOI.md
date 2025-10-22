# BAN DANG GAP LOI GI?

## ?? Loi: "FAILED! Could not create database"

### NGUYEN NHAN: 
May tinh chua co SQL Server

### GIAI PHAP:
**?? XEM FILE:** [KHONG_TIM_THAY_SQL_SERVER.md](KHONG_TIM_THAY_SQL_SERVER.md)

**Hoac cai dat nhanh:**
1. Tai LocalDB: https://go.microsoft.com/fwlink/?linkid=866658
2. Cai dat (5 phut)
3. Chay: `Setup-Database-Simple.bat`

---

## ?? Loi: "Cannot open database 'QuanLyQuanAn'"

### NGUYEN NHAN:
Database chua duoc tao

### GIAI PHAP:
```cmd
Setup-Database-Simple.bat
```

**Hoac xem:** [FIX_LOI_DATABASE.md](FIX_LOI_DATABASE.md)

---

## ?? Loi: "Login failed for user"

### NGUYEN NHAN:
Khong co quyen

### GIAI PHAP:
1. Chay Visual Studio AS ADMINISTRATOR
2. Hoac chay cmd AS ADMINISTRATOR
3. Thu lai

---

## ?? Loi: "sqlcmd is not recognized"

### NGUYEN NHAN:
Chua cai SQL Server Command Line Tools

### GIAI PHAP:
Cai dat SQL Server (bao gom sqlcmd):
- LocalDB: https://go.microsoft.com/fwlink/?linkid=866658
- SQL Server Express: https://www.microsoft.com/sql-server/sql-server-downloads

---

## ?? Khong biet dang gap loi gi?

### CHAY SCRIPT CHAN DOAN:
```cmd
Diagnose-SqlServer.bat
```

Script nay se:
- Kiem tra SQL Server
- Kiem tra ket noi
- Goi y giai phap

---

## ?? BANG TRA CUU NHANH

| Loi | File huong dan | Script |
|-----|----------------|--------|
| Khong co SQL Server | [KHONG_TIM_THAY_SQL_SERVER.md](KHONG_TIM_THAY_SQL_SERVER.md) | - |
| Khong tao duoc DB | [FIX_LOI_DATABASE.md](FIX_LOI_DATABASE.md) | `Setup-Database-Simple.bat` |
| Khong ket noi duoc | [KHAC_PHUC_LOI_DATABASE.md](KHAC_PHUC_LOI_DATABASE.md) | `Diagnose-SqlServer.bat` |
| Khong biet gap gi | [CHECKLIST.md](CHECKLIST.md) | `Diagnose-SqlServer.bat` |

---

## ?? QUY TRINH XU LY LOI

```
1. Chay: Diagnose-SqlServer.bat
   |
   v
2. Doc ket qua
   |
   +-- Co SQL Server? --> Khong --> Xem KHONG_TIM_THAY_SQL_SERVER.md
   |                          |
   |                          v
   |                      Cai dat LocalDB
   |                          |
   +-- Co --> Ket noi duoc?
              |
              +-- Khong --> Xem KHAC_PHUC_LOI_DATABASE.md
              |
              +-- Co --> Chay Setup-Database-Simple.bat
                         |
                         +-- Thanh cong --> Xong!
                         |
                         +-- That bai --> Xem FIX_LOI_DATABASE.md
```

---

## ?? VAN CAN HO TRO?

1. **Chay chan doan:**
   ```cmd
   Diagnose-SqlServer.bat
   ```

2. **Tao GitHub Issue:**
   - Dinh kem ket qua chan doan
   - Mo ta chi tiet loi
   - Link: https://github.com/MingC2704/QuanLyQuanAn/issues

3. **Xem tai lieu:**
   - [README.md](README.md) - Huong dan tong quat
   - [CHECKLIST.md](CHECKLIST.md) - Checklist day du

---

## ? CHECKLIST NHANH

Truoc khi hoi, hay dam bao ban da:

- [ ] Cai dat SQL Server (LocalDB hoac Express)
- [ ] Chay `Diagnose-SqlServer.bat`
- [ ] Chay `Setup-Database-Simple.bat`
- [ ] Kiem tra App.config
- [ ] Chay Visual Studio AS ADMINISTRATOR
- [ ] Khoi dong lai may (neu vua cai SQL Server)

---

**Meo:** Phan lon loi do chua cai SQL Server. Cai dat LocalDB chi mat 5 phut!
