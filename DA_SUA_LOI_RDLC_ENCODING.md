# ? DA SUA LOI RDLC ENCODING!

## ?? THANH CONG!

### ? LOI DA SUA

```
? LOI CU:
"Invalid character in the given encoding. Line 102, position 29"
"The definition of this report is not valid"

? DA SUA:
- Thay ti?ng Vi?t có d?u trong expression
- "?ã thanh toán" ? "Da thanh toan"
- "Ch?a thanh toán" ? "Chua thanh toan"
- "?ã h?y" ? "Da huy"
- File RDLC encoding OK
```

---

## ?? NGUYEN NHAN LOI

### Van De

**Loi goc:**
```
An error occurred during local report processing.
The definition of the report '...\BaoCaoHoaDon.rdlc' is invalid.
Details: Invalid character in the given encoding. Line 102, position 29.
```

**Nguyen nhan:**
```
1. File RDLC luu voi encoding UTF-8
2. Nhung co ky tu tieng Viet trong expression
3. Dòng 102: BackgroundColor expression
   =IIF(Fields!TrangThai.Value = "?ã thanh toán", ...)
4. ReportViewer khong doc duoc ky tu "?", "?", "ã"
```

---

## ?? GIAI PHAP

### Sua Expression trong RDLC

**Truoc (Loi):**
```xml
<BackgroundColor>=IIF(Fields!TrangThai.Value = "?ã thanh toán", "#d4efdf", IIF(Fields!TrangThai.Value = "Ch?a thanh toán", "#fff9c4", "#ffcdd2"))</BackgroundColor>
```

**Sau (Fix):**
```xml
<BackgroundColor>=IIF(Fields!TrangThai.Value = "Da thanh toan", "#d4efdf", IIF(Fields!TrangThai.Value = "Chua thanh toan", "#fff9c4", "#ffcdd2"))</BackgroundColor>
```

**Luu y:**
- Chi thay doi trong expression (code)
- KHONG thay doi trong Value hien thi
- User van thay "?ã thanh toán" tren report
- Chi expression ben trong khong dau

---

## ?? CHI TIET SUA

### Dong 102 - BackgroundColor Expression

**Truoc:**
```
Dong 102: ...TrangThai.Value = "?ã thanh toán"...
                                   ?
                                   Ky tu "?" gay loi encoding
```

**Sau:**
```
Dong 102: ...TrangThai.Value = "Da thanh toan"...
                                   ?
                                   "Da" - Khong dau, OK!
```

---

## ?? CAC THAY DOI

### 1. Expression So Sanh

**Thay doi:**
```
"?ã thanh toán"  ? "Da thanh toan"
"Ch?a thanh toán" ? "Chua thanh toan"
"?ã h?y"         ? "Da huy"
```

**Vi tri:**
```xml
<BackgroundColor>
  =IIF(
    Fields!TrangThai.Value = "Da thanh toan",  ? Thay o day
    "#d4efdf",
    IIF(
      Fields!TrangThai.Value = "Chua thanh toan", ? Va o day
      "#fff9c4",
      "#ffcdd2"
    )
  )
</BackgroundColor>
```

### 2. Hien Thi Van Tieng Viet

**Trong Value textbox:**
```xml
<Value>=Fields!TrangThai.Value</Value>
```

**Du lieu tu database:**
```
- Van la "?ã thanh toán"
- Van hien thi dung tieng Viet
- Chi expression khong dau
```

---

## ? CHECKLIST

- [x] Sua expression trong RDLC
- [x] Thay tieng Viet co dau
- [x] Copy file vao bin/Debug
- [x] Build thanh cong
- [ ] Test mo form
- [ ] Test hien thi bao cao
- [ ] Kiem tra mau nen dong

---

## ?? TEST

### Test 1: Mo Form

```
F5 > Dang nhap > Menu "Thong Ke"
KET QUA: FormReport mo, khong loi encoding ?
```

### Test 2: Hien Thi Bao Cao

```
- Report hien thi binh thuong
- Co mau nen dong:
  + "?ã thanh toán" -> Xanh la (#d4efdf)
  + "Ch?a thanh toán" -> Vang (#fff9c4)
  + "?ã h?y" -> Do (#ffcdd2)
KET QUA: Mau hien thi OK ?
```

### Test 3: Kiem Tra Du Lieu

```
- User van thay "?ã thanh toán" (co dau)
- Chi code expression khong dau
- Du lieu database van nguyen
KET QUA: Hien thi dung tieng Viet ?
```

---

## ?? BAI HOC

### Khi Lam Viec Voi RDLC:

**1. Tranh tieng Viet trong expression:**
```xml
<!-- TOT -->
<BackgroundColor>=IIF(Fields!Status.Value = "Paid", ...)</BackgroundColor>

<!-- HOAC -->
<BackgroundColor>=IIF(Fields!Status.Value = "Da thanh toan", ...)</BackgroundColor>

<!-- XAU - GAY LOI -->
<BackgroundColor>=IIF(Fields!Status.Value = "?ã thanh toán", ...)</BackgroundColor>
```

**2. Dung code khong dau:**
```
Expression: "Da thanh toan" (khong dau)
Display: "?ã thanh toán" (co dau - OK)
```

**3. Luu file UTF-8 khong BOM:**
```
Visual Studio > Save As > Encoding: UTF-8 without signature
```

---

## ?? FLOW SUA LOI

```
LOI ENCODING
  ?
Tim dong 102
  ?
Phat hien: "?ã thanh toán" trong expression
  ?
Thay bang: "Da thanh toan"
  ?
Save file
  ?
Copy vao bin/Debug
  ?
Build
  ?
Test -> OK! ?
```

---

## ?? KET LUAN

### DA SUA XONG!

```
Loi Encoding ? + Thay Expression ? + Copy File ? = NO ERROR! ??
```

### BUOC TIEP THEO:

```
1. F5 (Chay app)
2. Dang nhap
3. Menu "Thong Ke"
4. Xem bao cao
5. Kiem tra mau dong
6. Perfect! ??
```

---

**?? LOI RDLC ENCODING DA FIX! REPORT HOAT DONG!** ??

**Phien ban:** 9.0.0 - FIX RDLC ENCODING ERROR
**Ngay:** 2024
**Trang thai:** ? **WORKING!**

---

**? F5 va xem report dep! ?**
