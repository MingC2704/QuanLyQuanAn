# TAO DATABASE CHO SQLEXPRESS01
# Server: LAPTOP-9LR265B7\SQLEXPRESS01

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "TAO DATABASE QuanLyQuanAn" -ForegroundColor Cyan
Write-Host "Server: LAPTOP-9LR265B7\SQLEXPRESS01" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$serverInstance = "LAPTOP-9LR265B7\SQLEXPRESS01"
$sqlFile = "Database_QuanLyQuanAn.sql"

# Kiem tra file SQL
if (-not (Test-Path $sqlFile)) {
    Write-Host "[X] Khong tim thay file: $sqlFile" -ForegroundColor Red
    Read-Host "Nhan Enter de thoat"
    exit 1
}

Write-Host "[1] Kiem tra ket noi den SQL Server..." -ForegroundColor Yellow

# Test ket noi
try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = "Server=$serverInstance;Database=master;Integrated Security=True;Connection Timeout=5"
    $connection.Open()
    Write-Host "[OK] Ket noi thanh cong!" -ForegroundColor Green
    $connection.Close()
}
catch {
    Write-Host "[X] Khong the ket noi den SQL Server!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Chi tiet loi:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Vui long kiem tra:" -ForegroundColor Yellow
    Write-Host "  1. SQL Server dang chay" -ForegroundColor White
    Write-Host "  2. Instance name dung: SQLEXPRESS01" -ForegroundColor White
    Write-Host "  3. Windows Authentication duoc bat" -ForegroundColor White
    Write-Host ""
    Write-Host "Kiem tra service:" -ForegroundColor Cyan
    Write-Host "  sc query MSSQL`$SQLEXPRESS01" -ForegroundColor White
    Write-Host ""
    Read-Host "Nhan Enter de thoat"
    exit 1
}

Write-Host ""
Write-Host "[2] Dang tao database..." -ForegroundColor Yellow
Write-Host ""

# Doc va chay script SQL
try {
    $sqlScript = Get-Content $sqlFile -Raw -Encoding UTF8
    
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = "Server=$serverInstance;Database=master;Integrated Security=True"
    $connection.Open()
    
    $command = $connection.CreateCommand()
    
    # Chia script thanh cac batch (tach boi GO)
    $batches = $sqlScript -split '\r?\nGO\r?\n'
    
    $batchNumber = 0
    $totalBatches = ($batches | Where-Object { $_.Trim() -ne "" }).Count
    
    foreach ($batch in $batches) {
        if ($batch.Trim() -ne "") {
            $batchNumber++
            Write-Host "  Executing batch $batchNumber/$totalBatches..." -NoNewline
            $command.CommandText = $batch
            $command.ExecuteNonQuery() | Out-Null
            Write-Host " OK" -ForegroundColor Green
        }
    }
    
    $connection.Close()
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "[OK] TAO DATABASE THANH CONG!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Database: QuanLyQuanAn" -ForegroundColor White
    Write-Host "Server: $serverInstance" -ForegroundColor White
    Write-Host ""
    Write-Host "CONNECTION STRING:" -ForegroundColor Cyan
    Write-Host "Data Source=$serverInstance;Initial Catalog=QuanLyQuanAn;Integrated Security=True" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "File App.config da duoc cap nhat!" -ForegroundColor Green
    Write-Host ""
    Write-Host "BUOC TIEP THEO:" -ForegroundColor Cyan
    Write-Host "  1. Rebuild solution trong Visual Studio" -ForegroundColor White
    Write-Host "  2. Chay ung dung (F5)" -ForegroundColor White
    Write-Host "  3. Dang nhap: admin / admin" -ForegroundColor White
    Write-Host ""
    Write-Host "TAI KHOAN MAC DINH:" -ForegroundColor Cyan
    Write-Host "  - Admin:     admin / admin" -ForegroundColor White
    Write-Host "  - Quan Ly:   quanly / quanly123" -ForegroundColor White
    Write-Host "  - Nhan Vien: nhanvien1 / nhanvien123" -ForegroundColor White
    Write-Host ""
}
catch {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "[X] LOI KHI TAO DATABASE!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Chi tiet loi:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Goi y xu ly:" -ForegroundColor Yellow
    Write-Host "  1. Chay PowerShell AS ADMINISTRATOR" -ForegroundColor White
    Write-Host "  2. Kiem tra database chua ton tai" -ForegroundColor White
    Write-Host "  3. Xem file log de biet chi tiet" -ForegroundColor White
    Write-Host ""
}

Read-Host "Nhan Enter de thoat"
