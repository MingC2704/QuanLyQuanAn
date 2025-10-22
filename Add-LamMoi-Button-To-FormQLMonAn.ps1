# Script ?? thêm nút Làm M?i vào FormQLMonAn.Designer.cs
$designerFile = "QuanLyQuanAn.GUI\FormQLMonAn.Designer.cs"

# ??c n?i dung file
$content = Get-Content $designerFile -Raw

# Ki?m tra n?u ?ã có btnLamMoi
if ($content -match "btnLamMoi") {
    Write-Host "btnLamMoi ?ã t?n t?i trong file!" -ForegroundColor Yellow
    exit
}

# Thêm khai báo button vào ph?n khai báo components
$content = $content -replace '(this\.btnXoa = new System\.Windows\.Forms\.Button\(\);)', 
    '$1' + "`r`n            this.btnLamMoi = new System.Windows.Forms.Button();"

# Thêm button vào panelLeft.Controls
$content = $content -replace '(this\.panelLeft\.Controls\.Add\(this\.btnXoa\);)', 
    '$1' + "`r`n            this.panelLeft.Controls.Add(this.btnLamMoi);"

# Thêm c?u hình button (sau button Xóa)
$btnLamMoiConfig = @"
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(25, 530);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(270, 40);
            this.btnLamMoi.TabIndex = 19;
            this.btnLamMoi.Text = "Làm M?i";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
"@

# Thêm config sau btnXoa
$content = $content -replace '(this\.btnXoa\.Click \+= new System\.EventHandler\(this\.btnXoa_Click\);)', 
    '$1' + "`r`n$btnLamMoiConfig"

# Thêm khai báo cu?i file
$content = $content -replace '(private System\.Windows\.Forms\.Button btnXoa;)', 
    '$1' + "`r`n        private System.Windows.Forms.Button btnLamMoi;"

# Ghi l?i file
Set-Content -Path $designerFile -Value $content -Encoding UTF8

Write-Host "? ?ã thêm nút Làm M?i vào FormQLMonAn!" -ForegroundColor Green
