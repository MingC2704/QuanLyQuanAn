# ? CHECKLIST - SAU KHI RESTORE FILES

## ?? HOAN THANH ROI

- [x] Tao database QuanLyQuanAn
- [x] Insert du lieu mau
- [x] Fix encoding UTF-8
- [x] Fix constraints
- [x] Restore files Models tu Git
- [x] Restore files DAO tu Git
- [x] Xoa bin/obj folders
- [x] Tao cac file huong dan
- [x] Cap nhat README.md
- [x] Cap nhat START_HERE.md

## ?? CAN LAM TIEP

### BUOC 1: Mo Visual Studio
- [ ] Close Visual Studio (neu dang mo)
- [ ] Mo file: QuanLyQuanAn.sln
- [ ] Doi Visual Studio load xong

### BUOC 2: Rebuild Solution
- [ ] Menu: Build > Clean Solution
- [ ] Menu: Build > Rebuild Solution
- [ ] Hoac nhan: Ctrl + Shift + B
- [ ] Kiem tra Output: "Rebuild All: 3 succeeded, 0 failed"

### BUOC 3: Chay ung dung
- [ ] Nhan F5 hoac Debug > Start Debugging
- [ ] Form Login hien thi
- [ ] Login voi: admin / admin
- [ ] FormMain hien thi

## ?? TEST CHECKLIST

### Test 1: Login
- [ ] Username: admin
- [ ] Password: admin
- [ ] Click "Dang nhap"
- [ ] FormMain hien thi
- [ ] Khong co loi

### Test 2: Quan ly ban
- [ ] Menu: Chuc Nang > Quan Ly Ban
- [ ] Hien thi 12 ban
- [ ] Click chon 1 ban
- [ ] Thong tin hien thi o form ben trai
- [ ] Click "Them" - Them ban moi
- [ ] Click "Sua" - Sua ban
- [ ] Khong co loi

### Test 3: Quan ly mon an
- [ ] Menu: Chuc Nang > Quan Ly Mon An
- [ ] Hien thi 22 mon
- [ ] Click chon 1 mon
- [ ] Hinh anh hien thi (neu co)
- [ ] Click "Chon anh" - Upload hinh moi
- [ ] Click "Them" - Them mon moi
- [ ] Click "Sua" - Sua mon
- [ ] Khong co loi

### Test 4: Ban hang - QUAN TRONG!
- [ ] Menu: Ban Hang
- [ ] Tab "Ban": Hien thi 12 ban mau trang
- [ ] Click chon ban -> KHONG bi loi CHECK constraint
- [ ] Label hien thi: [Ban XX]
- [ ] Tab "Mon An": Hien thi danh muc
- [ ] Click danh muc -> Popup mon an hien thi
- [ ] Click mon -> Nhap so luong -> OK
- [ ] DataGridView hien thi mon da chon
- [ ] Cot: Mon an | SL | Don gia | Thanh tien
- [ ] Nhap giam gia -> Tu dong tinh thanh tien
- [ ] Click "Thanh toan"
- [ ] Popup xac nhan hien thi
- [ ] Chon phuong thuc: Tien mat
- [ ] Click "Xac nhan"
- [ ] Thanh toan thanh cong
- [ ] Ban chuyen ve mau trang (Trong)
- [ ] Label [Ban XX] bi xoa

### Test 5: Doi ban
- [ ] Chon Ban 01 -> Order 2 mon
- [ ] Chon Ban 02 -> Order 3 mon
- [ ] Quay lai Ban 01 -> Van hien thi 2 mon
- [ ] Label hien thi: [Ban 01]

## ?? NEU BI LOI

### Loi build (Models/DAO not found)
- [ ] Close Visual Studio hoan toan
- [ ] Xoa tat ca folder bin/
- [ ] Xoa tat ca folder obj/
- [ ] Mo lai Visual Studio
- [ ] Clean Solution
- [ ] Rebuild Solution

### Loi chon ban (CHECK constraint)
- [ ] Chay: Fix-QuestionMark-Final.bat
- [ ] Kiem tra log: fix-result.log
- [ ] Rebuild Solution
- [ ] Chay lai app
- [ ] Test chon ban

### Loi khac
- [ ] Xem file: XU_LY_LOI.md
- [ ] Xem file: XU_LY_LOI_CHON_BAN.md
- [ ] Tao issue tren GitHub

## ?? GIT (TUY CHON)

Neu muon commit:

- [ ] `git status` - Xem thay doi
- [ ] `git add .` - Add tat ca files
- [ ] `git commit -m "Setup complete + Fix encoding"` - Commit
- [ ] `git push origin master` - Push len GitHub

## ?? KIEM TRA CUOI CUNG

### Database:
- [ ] SSMS: Connect thanh cong
- [ ] Database QuanLyQuanAn ton tai
- [ ] 7 bang: Users, Ban, MonAn, DanhMuc, HoaDon, ChiTietHoaDon, KhachHang
- [ ] Data: 3 users, 12 ban, 22 mon, 5 danh muc

### Project:
- [ ] Solution Explorer: 3 projects
- [ ] QuanLyQuanAn.DAL: Co folder Models/ va DAO/
- [ ] Files Models: 6 files (.cs)
- [ ] Files DAO: 6 files (.cs)
- [ ] Build: Success (0 errors)

### App:
- [ ] Chay duoc (F5)
- [ ] Login OK
- [ ] Quan ly ban OK
- [ ] Quan ly mon OK
- [ ] Ban hang OK
- [ ] Thanh toan OK

## ?? HOAN THANH KHI

- [ ] Tat ca checklist tren da duoc danh dau ?
- [ ] App chay khong loi
- [ ] Cac chuc nang hoat dong binh thuong
- [ ] Database ket noi thanh cong

## ?? HO TRO

Neu van con van de:
1. Xem lai cac file huong dan
2. Chay lai script fix
3. Tao issue tren GitHub

---

**TRANG THAI HIEN TAI:**
- Database: ? READY
- Files: ? RESTORED  
- Project: ? CAN REBUILD

**HANH DONG TIEP THEO:**
MO VISUAL STUDIO VA REBUILD!

---

**Updated:** 2024
**Version:** 1.3.1 - Final Setup
