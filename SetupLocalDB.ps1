# Setup LocalDB cho Quản Lý Quán Ăn
# PowerShell Script

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " SETUP LOCALDB CHO QUẢN LÝ QUÁN ĂN" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra LocalDB
Write-Host "[1/4] Kiểm tra LocalDB..." -ForegroundColor Yellow
try {
    $localDBInfo = sqllocaldb info MSSQLLocalDB 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ LocalDB đã được cài đặt" -ForegroundColor Green
    } else {
        throw "LocalDB không tồn tại"
    }
} catch {
    Write-Host "❌ LocalDB chưa được cài đặt!" -ForegroundColor Red
    Write-Host "💡 Hãy cài Visual Studio hoặc SQL Server Express với LocalDB" -ForegroundColor Yellow
    pause
    exit 1
}

# Khởi động LocalDB
Write-Host ""
Write-Host "[2/4] Khởi động LocalDB..." -ForegroundColor Yellow
try {
    sqllocaldb start MSSQLLocalDB 2>&1 | Out-Null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ LocalDB đã khởi động" -ForegroundColor Green
    } else {
        Write-Host "⚠️ LocalDB đã đang chạy" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠️ Lỗi khi khởi động LocalDB" -ForegroundColor Yellow
}

# Tạo database
Write-Host ""
Write-Host "[3/4] Tạo database từ script..." -ForegroundColor Yellow
$createScript = "Database\CreateDatabase.sql"
if (Test-Path $createScript) {
    try {
        sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i $createScript
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ Database đã được tạo" -ForegroundColor Green
        } else {
            throw "Lỗi khi tạo database"
        }
    } catch {
        Write-Host "❌ Lỗi khi tạo database!" -ForegroundColor Red
        Write-Host $_.Exception.Message -ForegroundColor Red
        pause
        exit 1
    }
} else {
    Write-Host "❌ Không tìm thấy file $createScript" -ForegroundColor Red
    pause
    exit 1
}

# Cấp quyền
Write-Host ""
Write-Host "[4/4] Cấp quyền truy cập..." -ForegroundColor Yellow
$permScript = "Database\GrantPermissions.sql"
if (Test-Path $permScript) {
    try {
        sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i $permScript 2>&1 | Out-Null
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ Đã cấp quyền truy cập" -ForegroundColor Green
        } else {
            Write-Host "⚠️ Không thể chạy script cấp quyền (có thể đã được cấp)" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "⚠️ Lỗi khi cấp quyền" -ForegroundColor Yellow
    }
} else {
    Write-Host "⚠️ Không tìm thấy file $permScript" -ForegroundColor Yellow
}

# Hoàn thành
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " ✅ SETUP HOÀN TẤT!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Bây giờ bạn có thể:" -ForegroundColor White
Write-Host "1. Mở Visual Studio" -ForegroundColor White
Write-Host "2. Build Solution (Ctrl+Shift+B)" -ForegroundColor White
Write-Host "3. Chạy ứng dụng (F5)" -ForegroundColor White
Write-Host ""
Write-Host "Hoặc kiểm tra database trong SSMS:" -ForegroundColor White
Write-Host "Server: (localdb)\MSSQLLocalDB" -ForegroundColor Cyan
Write-Host "Database: QuanLyQuanAn" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra database
Write-Host "Kiểm tra database..." -ForegroundColor Yellow
try {
    $checkQuery = "SELECT name FROM sys.databases WHERE name = 'QuanLyQuanAn'"
    $result = sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q $checkQuery -h -1
    if ($result -match "QuanLyQuanAn") {
        Write-Host "✅ Database QuanLyQuanAn đã tồn tại" -ForegroundColor Green
        
        # Đếm số bảng
        $countQuery = "USE QuanLyQuanAn; SELECT COUNT(*) FROM sys.tables"
        $tableCount = sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q $countQuery -h -1
        Write-Host "📊 Số bảng trong database: $tableCount" -ForegroundColor Cyan
    } else {
        Write-Host "⚠️ Không tìm thấy database QuanLyQuanAn" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠️ Không thể kiểm tra database" -ForegroundColor Yellow
}

Write-Host ""
pause
