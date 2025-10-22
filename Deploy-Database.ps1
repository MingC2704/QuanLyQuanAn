# TAO DATABASE QuanLyQuanAn - PowerShell Script
# Encoding: UTF-8

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "KIEM TRA VA TAO DATABASE QuanLyQuanAn" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Ham kiem tra SQL Server
function Test-SqlServer {
    param([string]$ServerInstance)
    
    try {
        $connection = New-Object System.Data.SqlClient.SqlConnection
        $connection.ConnectionString = "Server=$ServerInstance;Database=master;Integrated Security=True;Connection Timeout=5"
        $connection.Open()
        $connection.Close()
        return $true
    }
    catch {
        return $false
    }
}

Write-Host "[1] Dang kiem tra SQL Server..." -ForegroundColor Yellow

# Danh sach cac server can kiem tra
$servers = @(
    @{Name="SQL Server LocalDB"; Instance="(localdb)\MSSQLLocalDB"; Priority=1},
    @{Name="SQL Server"; Instance="."; Priority=2},
    @{Name="SQL Server Express"; Instance=".\SQLEXPRESS"; Priority=3}
)

$selectedServer = $null

foreach ($server in $servers | Sort-Object Priority) {
    Write-Host "  - Kiem tra $($server.Name)..." -NoNewline
    
    if (Test-SqlServer -ServerInstance $server.Instance) {
        Write-Host " OK" -ForegroundColor Green
        $selectedServer = $server.Instance
        break
    }
    else {
        Write-Host " Khong co" -ForegroundColor Gray
    }
}

if ($null -eq $selectedServer) {
    Write-Host ""
    Write-Host "X KHONG TIM THAY SQL SERVER!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Vui long cai dat mot trong cac phien ban:" -ForegroundColor Yellow
    Write-Host "  - SQL Server LocalDB (khuyen nghi)" -ForegroundColor White
    Write-Host "  - SQL Server Express" -ForegroundColor White
    Write-Host "  - SQL Server" -ForegroundColor White
    Write-Host ""
    Write-Host "Tai xuong tai: https://www.microsoft.com/sql-server/sql-server-downloads" -ForegroundColor Cyan
    Write-Host ""
    Read-Host "Nhan Enter de thoat"
    exit 1
}

Write-Host ""
Write-Host "[2] Dang tao database voi server: $selectedServer" -ForegroundColor Yellow
Write-Host ""

# Kiem tra file SQL co ton tai khong
$sqlFile = "Database_QuanLyQuanAn.sql"
if (-not (Test-Path $sqlFile)) {
    Write-Host "X Khong tim thay file: $sqlFile" -ForegroundColor Red
    Read-Host "Nhan Enter de thoat"
    exit 1
}

# Chay script SQL
try {
    $sqlScript = Get-Content $sqlFile -Raw -Encoding UTF8
    
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = "Server=$selectedServer;Database=master;Integrated Security=True"
    $connection.Open()
    
    $command = $connection.CreateCommand()
    
    # Chia script thanh cac batch (tach boi GO)
    $batches = $sqlScript -split '\r?\nGO\r?\n'
    
    $batchNumber = 0
    foreach ($batch in $batches) {
        if ($batch.Trim() -ne "") {
            $batchNumber++
            Write-Host "  Executing batch $batchNumber..." -NoNewline
            $command.CommandText = $batch
            $command.ExecuteNonQuery() | Out-Null
            Write-Host " OK" -ForegroundColor Green
        }
    }
    
    $connection.Close()
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "- TAO DATABASE THANH CONG!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Database: QuanLyQuanAn" -ForegroundColor White
    Write-Host "Server: $selectedServer" -ForegroundColor White
    Write-Host ""
    Write-Host "BUOC TIEP THEO:" -ForegroundColor Cyan
    Write-Host "1. Mo file App.config trong thu muc QuanLyQuanAn.GUI" -ForegroundColor White
    Write-Host "2. Cap nhat connection string:" -ForegroundColor White
    Write-Host "   Data Source=$selectedServer;Initial Catalog=QuanLyQuanAn;Integrated Security=True" -ForegroundColor Yellow
    Write-Host "3. Chay ung dung va dang nhap voi:" -ForegroundColor White
    Write-Host "   - Tai khoan: admin" -ForegroundColor White
    Write-Host "   - Mat khau: admin" -ForegroundColor White
    Write-Host ""
    
    # Tu dong cap nhat App.config neu co the
    $appConfigPath = "QuanLyQuanAn.GUI\App.config"
    if (Test-Path $appConfigPath) {
        Write-Host "Ban co muon tu dong cap nhat App.config? (Y/N): " -NoNewline -ForegroundColor Cyan
        $response = Read-Host
        
        if ($response -eq 'Y' -or $response -eq 'y') {
            try {
                [xml]$config = Get-Content $appConfigPath
                $connectionString = $config.configuration.connectionStrings.add | Where-Object { $_.name -eq 'QuanLyQuanAnDB' }
                if ($connectionString) {
                    $connectionString.connectionString = "Data Source=$selectedServer;Initial Catalog=QuanLyQuanAn;Integrated Security=True"
                    $config.Save((Resolve-Path $appConfigPath))
                    Write-Host "- Da cap nhat App.config thanh cong!" -ForegroundColor Green
                }
            }
            catch {
                Write-Host "X Khong the tu dong cap nhat. Vui long cap nhat thu cong." -ForegroundColor Red
            }
        }
    }
}
catch {
    Write-Host ""
    Write-Host "X LOI KHI TAO DATABASE!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Chi tiet loi:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Vui long kiem tra va thu lai." -ForegroundColor Yellow
}

Write-Host ""
Read-Host "Nhan Enter de thoat"
