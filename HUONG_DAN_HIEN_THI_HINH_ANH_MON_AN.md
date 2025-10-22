# ?? H??NG D?N HI?N TH? HÌNH ?NH MÓN ?N

## ?? 3 PH??NG PHÁP HI?N TH? HÌNH ?NH

### ? PH??NG PHÁP 1: BackgroundImage (??N GI?N NH?T - KHUY?N NGH?)

**?u ?i?m:**
- ? ??n gi?n, d? code
- ? Hình ?nh làm n?n, text hi?n th? trên hình
- ? T? ??ng scale theo button
- ? Không c?n PictureBox

**Code m?u áp d?ng vào FormBanHang.cs:**

```csharp
private void ShowMonAnMenu(int maDanhMuc)
{
    try
    {
        List<MonAn> monAns = MonAnBUS.Instance.GetMonAnByDanhMuc(maDanhMuc);

        if (monAns.Count == 0)
        {
            MessageBox.Show("Danh m?c này ch?a có món ?n!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // T?o form popup
        Form formMenu = new Form();
        formMenu.Text = "Ch?n món ?n";
        formMenu.Size = new Size(650, 700);
        formMenu.StartPosition = FormStartPosition.CenterParent;

        FlowLayoutPanel flpMon = new FlowLayoutPanel();
        flpMon.Dock = DockStyle.Fill;
        flpMon.AutoScroll = true;
        flpMon.Padding = new Padding(10);
        formMenu.Controls.Add(flpMon);

        foreach (MonAn mon in monAns)
        {
            Button btnMon = new Button();
            btnMon.Size = new Size(180, 200); // T?ng size
            btnMon.Tag = mon;
            btnMon.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnMon.Margin = new Padding(8);
            btnMon.FlatStyle = FlatStyle.Flat;
            btnMon.FlatAppearance.BorderSize = 2;
            btnMon.FlatAppearance.BorderColor = Color.Gray;
            btnMon.ForeColor = Color.White; // Text màu tr?ng
            btnMon.TextAlign = ContentAlignment.BottomCenter; // Text ? d??i
            btnMon.Cursor = Cursors.Hand;
            
            // ? HI?N TH? HÌNH ?NH
            if (!string.IsNullOrEmpty(mon.HinhAnh) && System.IO.File.Exists(mon.HinhAnh))
            {
                try
                {
                    // Load hình
                    Image img = Image.FromFile(mon.HinhAnh);
                    
                    // Set làm background
                    btnMon.BackgroundImage = img;
                    btnMon.BackgroundImageLayout = ImageLayout.Zoom;
                    
                    btnMon.Text = $"{mon.TenMonAn}\n{mon.DonGia:N0} VN?";
                }
                catch
                {
                    // Hình l?i ? dùng màu n?n
                    btnMon.BackColor = Color.LightBlue;
                    btnMon.ForeColor = Color.Black;
                    btnMon.Text = $"{mon.TenMonAn}\n{mon.DonGia:N0} VN?\n(L?i hình)";
                }
            }
            else
            {
                // Không có hình
                btnMon.BackColor = Color.LightBlue;
                btnMon.ForeColor = Color.Black;
                btnMon.Text = $"{mon.TenMonAn}\n{mon.DonGia:N0} VN?";
            }
            
            btnMon.Click += (s, e) =>
            {
                ThemMonVaoHoaDon(mon);
                formMenu.Close();
            };

            flpMon.Controls.Add(btnMon);
        }

        formMenu.ShowDialog();
    }
    catch (Exception ex)
    {
        MessageBox.Show("L?i: " + ex.Message, "L?i",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

---

### ? PH??NG PHÁP 2: Panel + PictureBox (??P H?N)

```csharp
foreach (MonAn mon in monAns)
{
    // Panel ch?a m?i món
    Panel panelMon = new Panel();
    panelMon.Size = new Size(200, 230);
    panelMon.Margin = new Padding(5);
    panelMon.BorderStyle = BorderStyle.FixedSingle;
    panelMon.BackColor = Color.White;
    panelMon.Cursor = Cursors.Hand;

    // PictureBox hi?n th? hình
    PictureBox picMon = new PictureBox();
    picMon.Size = new Size(180, 150);
    picMon.Location = new Point(10, 10);
    picMon.SizeMode = PictureBoxSizeMode.Zoom;

    if (!string.IsNullOrEmpty(mon.HinhAnh) && File.Exists(mon.HinhAnh))
    {
        picMon.Image = Image.FromFile(mon.HinhAnh);
    }
    else
    {
        picMon.BackColor = Color.LightGray;
    }

    // Label tên
    Label lblTen = new Label();
    lblTen.Text = mon.TenMonAn;
    lblTen.Location = new Point(10, 165);
    lblTen.Size = new Size(180, 25);
    lblTen.Font = new Font("Segoe UI", 10, FontStyle.Bold);
    lblTen.TextAlign = ContentAlignment.MiddleCenter;

    // Label giá
    Label lblGia = new Label();
    lblGia.Text = $"{mon.DonGia:N0} VN?";
    lblGia.Location = new Point(10, 190);
    lblGia.Size = new Size(180, 25);
    lblGia.ForeColor = Color.Red;
    lblGia.TextAlign = ContentAlignment.MiddleCenter;

    panelMon.Controls.Add(picMon);
    panelMon.Controls.Add(lblTen);
    panelMon.Controls.Add(lblGia);

    // Click event
    panelMon.Click += (s, e) => { ThemMonVaoHoaDon(mon); formMenu.Close(); };
    
    flpMon.Controls.Add(panelMon);
}
```

---

## ?? KHUY?N NGH?

**Dùng Ph??ng Pháp 1** n?u b?n:
- ? Mu?n code ??n gi?n
- ? C?n làm nhanh
- ? D? án nh?

**Dùng Ph??ng Pháp 2** n?u b?n:
- ? Mu?n UI ??p h?n
- ? C?n tách bi?t hình và text
- ? D? án chuyên nghi?p

---

## ?? L?U Ý QUAN TR?NG

### 1. ???ng D?n Hình ?nh

```csharp
// ? ?ÚNG - ???ng d?n tuy?t ??i
mon.HinhAnh = "C:\\QuanLyQuanAn\\Images\\pho.jpg"

// ? ?ÚNG - ???ng d?n t??ng ??i
mon.HinhAnh = "Images\\pho.jpg"

// Chuy?n ??i t??ng ??i sang tuy?t ??i:
string fullPath = Path.Combine(Application.StartupPath, mon.HinhAnh);
```

### 2. T? Ch?c Th? M?c

```
QuanLyQuanAn.GUI/
??? bin/Debug/
    ??? Images/
        ??? MonAn/
            ??? pho.jpg
            ??? bun.jpg
            ??? com.jpg
```

### 3. Gi?i Phóng B? Nh?

```csharp
// Khi ?óng form
formMenu.FormClosing += (s, e) =>
{
    foreach (Control c in flpMon.Controls)
    {
        if (c is Button btn && btn.BackgroundImage != null)
        {
            btn.BackgroundImage.Dispose();
        }
    }
};
```

---

## ? CHECKLIST

- [ ] Copy hình ?nh vào th? m?c Images/MonAn
- [ ] Update ???ng d?n trong database
- [ ] Thay code ShowMonAnMenu()
- [ ] Test v?i món có hình
- [ ] Test v?i món không có hình
- [ ] Test gi?i phóng memory

---

**B?n mu?n tôi giúp implement ph??ng pháp nào?** ??
