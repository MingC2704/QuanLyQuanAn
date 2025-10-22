# SUA LOI: DATAGRIDVIEW KHONG HIEN THI COT

## VAN DE

DataGridView "CHI TIET HOA DON" trong FormBanHang:
- ? Khong hien thi header cua cot
- ? Khong co ten cot: Mon an, SL, Don gia, Thanh tien
- ? Bang trong trang

## NGUYEN NHAN

- DataGridView khong co columns duoc setup trong Designer
- Method SetupDataGridView() co the bi goi sai thu tu
- Columns bi clear nhung khong duoc tao lai

## GIAI PHAP

### Da sua trong FormBanHang.cs:

#### 1. Sap xep lai thu tu khoi tao:
```csharp
private void FormBanHang_Load(object sender, EventArgs e)
{
    SetupDataGridView(); // Goi dau tien
    LoadBan();
    LoadDanhMuc();
    txtGiamGia.Text = "0";
}
```

#### 2. Cai thien SetupDataGridView():
```csharp
private void SetupDataGridView()
{
    // Clear columns cu
    dataGridView1.Columns.Clear();
    dataGridView1.Rows.Clear();
    
    // Tao columns moi
    dataGridView1.Columns.Add("TenMonAn", "Món ?n");
    dataGridView1.Columns.Add("SoLuong", "SL");
    dataGridView1.Columns.Add("DonGia", "??n giá");
    dataGridView1.Columns.Add("ThanhTien", "Thành ti?n");
    dataGridView1.Columns.Add("MaChiTiet", "Mã CT");
    dataGridView1.Columns.Add("MaMonAn", "Mã món");

    // Cau hinh width
    dataGridView1.Columns["TenMonAn"].Width = 200;
    dataGridView1.Columns["TenMonAn"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    dataGridView1.Columns["SoLuong"].Width = 60;
    dataGridView1.Columns["DonGia"].Width = 100;
    dataGridView1.Columns["ThanhTien"].Width = 120;
    
    // An cot khong can thiet
    dataGridView1.Columns["MaChiTiet"].Visible = false;
    dataGridView1.Columns["MaMonAn"].Visible = false;

    // Format so
    dataGridView1.Columns["DonGia"].DefaultCellStyle.Format = "N0";
    dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
    
    // Canh le
    dataGridView1.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    dataGridView1.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    dataGridView1.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

    // Style cho header
    dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
    dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
    dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
    dataGridView1.ColumnHeadersHeight = 35;
    dataGridView1.EnableHeadersVisualStyles = false;
}
```

## KET QUA

### Truoc khi sua:
```
+------------------------+
| CHI TIET HOA DON      |
+------------------------+
| (Khong co cot)        |
| (Blank grid)          |
+------------------------+
```

### Sau khi sua:
```
+------------------------------------------+
| CHI TIET HOA DON                        |
+------------------------------------------+
| Mon an        | SL | Don gia | Thanh tien |
|---------------|-----|---------|------------|
| (Du lieu)     | 2   | 50,000  | 100,000   |
+------------------------------------------+
```

## CAC COT

| Ten cot | Hien thi | Width | Format | Canh le |
|---------|----------|-------|--------|---------|
| **TenMonAn** | "Món ?n" | Fill | - | Left |
| **SoLuong** | "SL" | 60 | - | Center |
| **DonGia** | "??n giá" | 100 | N0 | Right |
| **ThanhTien** | "Thành ti?n" | 120 | N0 | Right |
| MaChiTiet | - | Hidden | - | - |
| MaMonAn | - | Hidden | - | - |

## STYLE

### Header:
- Mau nen: Xanh da troi (#2980B9)
- Mau chu: Trang
- Font: Bold 10pt
- Height: 35px

### Cells:
- So tien: Format "N0" (1,000,000)
- Canh phai: Don gia, Thanh tien
- Canh giua: So luong

## FILE DA SUA

- `QuanLyQuanAn.GUI\FormBanHang.cs`

## BUILD

? Build thanh cong
? Khong co loi

## TEST

### BUOC 1: Chay ung dung
```
F5
```

### BUOC 2: Mo form Ban Hang
```
Menu > Ban Hang
```

### BUOC 3: Kiem tra
- [ ] Header hien thi: "Mon an", "SL", "Don gia", "Thanh tien"
- [ ] Header mau xanh, chu trang
- [ ] Columns co width hop ly
- [ ] Chon ban > Order mon: Du lieu hien thi dung

### BUOC 4: Test order mon
1. Chon ban (mau trang)
2. Chon danh muc
3. Chon mon an
4. Nhap so luong
5. Kiem tra du lieu hien thi trong grid

**Ket qua mong doi:**
```
| Mon an          | SL | Don gia  | Thanh tien |
|-----------------|-----|----------|------------|
| Com Ga Xoi Mo   | 2   | 45,000   | 90,000     |
| Ca Phe Sua Da   | 2   | 20,000   | 40,000     |
```

## LUU Y

1. **DataGridView PHAI duoc setup TRUOC khi load data**
   - Goi `SetupDataGridView()` trong `FormBanHang_Load()`
   - Setup truoc khi `LoadBan()` va `LoadDanhMuc()`

2. **Khong bind truc tiep DataSource**
   - Dung `dataGridView1.Rows.Add()` de them tung dong
   - Tranh dung `dataGridView1.DataSource = list` vi se mat columns da setup

3. **EnableHeadersVisualStyles = false**
   - Bat buoc de ap dung custom header style
   - Neu khong set, header se dung Windows theme mac dinh

## TROUBLESHOOTING

### Van khong thay cot?

**Giai phap 1: Rebuild**
```
Clean Solution > Rebuild Solution
```

**Giai phap 2: Check Designer**
Mo `FormBanHang.Designer.cs`, tim `dataGridView1`:
- Dam bao KHONG co `dataGridView1.DataSource = ...`
- Dam bao KHONG co setup columns trong Designer

**Giai phap 3: Test code**
Them vao `SetupDataGridView()`:
```csharp
MessageBox.Show("Columns count: " + dataGridView1.Columns.Count);
```

Neu count = 0 sau khi setup, co loi trong code.

## NANG CAP TIEP THEO

### 1. Them nut "Sua so luong":
```csharp
private void btnSuaSoLuong_Click(object sender, EventArgs e)
{
    // Cho phep sua so luong mon da order
}
```

### 2. Double-click de sua:
```csharp
private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
{
    if (e.ColumnIndex == dataGridView1.Columns["SoLuong"].Index)
    {
        // Cho phep sua so luong
    }
}
```

### 3. Context menu (Right-click):
```csharp
- Sua so luong
- Xoa mon
- Them ghi chu
```

---

**Phien ban**: 1.2.3
**Build**: Thanh cong ?
**Trang thai**: San sang su dung
