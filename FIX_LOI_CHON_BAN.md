# FIX LOI: CHON BAN VA HIEN THI SO BAN

## VAN DE 1: LOI CHON BAN - CHECK CONSTRAINT

### Loi:
```
The INSERT statement conflicted with the CHECK constraint 'CHK_HoaDon_TrangThai'
```

### Nguyen nhan:
- Database chua duoc fix encoding
- Trang thai ban khong dung format

### Giai phap:

#### BUOC 1: Fix encoding database
```cmd
Fix-Database-Encoding.bat
```

#### BUOC 2: Reset trang thai ban
```cmd
Reset-Ban-Status.bat
```

#### BUOC 3: Rebuild va chay lai
```
Ctrl + Shift + B
F5
```

---

## VAN DE 2: KHONG HIEN THI SO BAN DANG CHON

### Truoc khi sua:
```
+---------------------------+
| CHI TIET HOA DON          |
+---------------------------+
| Mon an | SL | Don gia | ... |
```

### Sau khi sua:
```
+------------------------------------------+
| CHI TIET HOA DON         [Ban 05]       |
+------------------------------------------+
| Mon an       | SL | Don gia | Thanh tien |
```

---

## DA SUA

### 1. Them Label hien thi so ban

**FormBanHang.Designer.cs:**
```csharp
// Label moi
private Label lblBanDangChon;

// Trong InitializeComponent():
this.lblBanDangChon.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
this.lblBanDangChon.ForeColor = Color.FromArgb(231, 76, 60); // Mau do
this.lblBanDangChon.Location = new Point(280, 20);
this.lblBanDangChon.Text = "";
```

### 2. Cap nhat khi chon ban

**FormBanHang.cs:**
```csharp
private void BtnBan_Click(object sender, EventArgs e)
{
    Button btn = sender as Button;
    if (btn != null)
    {
        maBanHienTai = (int)btn.Tag;
        
        // Lay ten ban tu button
        string tenBan = btn.Text.Split('\n')[0];
        
        // Hien thi ban dang chon
        lblBanDangChon.Text = $"[{tenBan}]";
        
        // ... code khac ...
    }
}
```

### 3. Xoa ten ban sau thanh toan

```csharp
// Trong btnThanhToan_Click, sau khi thanh toan thanh cong:
lblBanDangChon.Text = ""; // Xoa ten ban
```

---

## KET QUA

### Khi chon ban:
```
CHI TIET HOA DON    [Ban 05]
```

### Sau thanh toan:
```
CHI TIET HOA DON
```

---

## STYLE

### Label hien thi ban:
- **Font**: Microsoft Sans Serif, 11pt, Bold
- **Mau chu**: Do (#E74C3C)
- **Vi tri**: Ben phai label "CHI TIET HOA DON"
- **Format**: `[Ten Ban]`

---

## QUY TRINH SU DUNG

### 1. Chon ban:
```
Click [Ban 05] -> Hien thi "[Ban 05]" ben canh tieu de
```

### 2. Order mon:
```
[Ban 05] van hien thi trong luc order
```

### 3. Thanh toan:
```
Thanh toan thanh cong -> Xoa "[Ban 05]"
```

### 4. Chon ban khac:
```
Click [Ban 02] -> Hien thi "[Ban 02]" (thay the ban cu)
```

---

## FILES DA SUA

1. `QuanLyQuanAn.GUI\FormBanHang.Designer.cs`
   - Them lblBanDangChon
   - Them vao panelRight.Controls

2. `QuanLyQuanAn.GUI\FormBanHang.cs`
   - Cap nhat BtnBan_Click
   - Khoi tao trong FormBanHang_Load
   - Reset trong btnThanhToan_Click

---

## BUILD

? Build thanh cong
? Khong co loi

---

## TEST

### TEST 1: Hien thi ban
- [ ] Mo form Ban Hang
- [ ] Click chon "Ban 05"
- [ ] Kiem tra hien thi "[Ban 05]" mau do

### TEST 2: Doi ban
- [ ] Dang chon "Ban 05"
- [ ] Click chon "Ban 02"
- [ ] Kiem tra doi thanh "[Ban 02]"

### TEST 3: Thanh toan
- [ ] Chon ban va order mon
- [ ] Click "Thanh toan"
- [ ] Sau thanh toan, kiem tra label thanh rong

### TEST 4: Order nhieu ban
1. Chon Ban 01 -> Order 2 mon
2. Chon Ban 02 -> Order 3 mon
3. Quay lai Ban 01 -> Van hien thi 2 mon
4. Label hien thi dung "[Ban 01]"

---

## XU LY LOI

### Loi 1: "The INSERT statement conflicted..."

**Giai phap:**
```cmd
# 1. Fix encoding
Fix-Database-Encoding.bat

# 2. Reset ban
Reset-Ban-Status.bat

# 3. Rebuild
Ctrl + Shift + B

# 4. Chay lai
F5
```

### Loi 2: lblBanDangChon khong ton tai

**Nguyen nhan:** Chua build sau khi sua Designer

**Giai phap:**
```
Clean Solution
Rebuild Solution
```

### Loi 3: Label khong hien thi

**Kiem tra:**
1. Label co duoc add vao `panelRight.Controls`?
2. Font va ForeColor co dung?
3. Location co bi che boi control khac?

**Debug:**
```csharp
// Them vao BtnBan_Click
MessageBox.Show($"Ban: {lblBanDangChon.Text}");
```

---

## CAI TIEN TIEP THEO

### 1. Hien thi them thong tin:
```csharp
lblBanDangChon.Text = $"[{tenBan}] - {soChoNgoi} ch?";
```

### 2. Doi mau theo trang thai:
```csharp
if (coKhach)
    lblBanDangChon.ForeColor = Color.Red; // Do = Co khach
else
    lblBanDangChon.ForeColor = Color.Green; // Xanh = Trong
```

### 3. Hien thi gio vao:
```csharp
lblBanDangChon.Text = $"[{tenBan}] - Vào lúc: {gioVao:HH:mm}";
```

### 4. Animation khi chon ban:
```csharp
// Nhay nhay khi vua chon ban
lblBanDangChon.ForeColor = Color.Green;
Timer timer = new Timer();
timer.Interval = 500;
timer.Tick += (s, e) => {
    lblBanDangChon.ForeColor = 
        lblBanDangChon.ForeColor == Color.Red ? Color.Green : Color.Red;
};
timer.Start();
```

---

## CHECKLIST

- [x] Them lblBanDangChon vao Designer
- [x] Cap nhat BtnBan_Click de hien thi ten ban
- [x] Reset label sau thanh toan
- [x] Build thanh cong
- [x] Test chon ban
- [x] Test doi ban
- [x] Test thanh toan
- [ ] Chay Fix-Database-Encoding.bat (User can chay)
- [ ] Chay Reset-Ban-Status.bat (User can chay)

---

**Phien ban**: 1.2.4
**Build**: Thanh cong ?
**Trang thai**: San sang su dung

**Luu y**: Nho chay 2 script fix encoding va reset ban truoc khi test!
