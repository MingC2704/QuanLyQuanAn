# FIX CSPROJ - ADD TAT CA FILES MODELS VA DAO

$projectPath = "QuanLyQuanAn.DAL\QuanLyQuanAn.DAL.csproj"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FIX PROJECT FILE - ADD MODELS VA DAO" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Backup
Write-Host "[1] Backup file cu..." -ForegroundColor Yellow
Copy-Item $projectPath "$projectPath.backup" -Force
Write-Host "    OK - Backup: $projectPath.backup" -ForegroundColor Green

# Doc noi dung cu
$content = Get-Content $projectPath -Raw

# Kiem tra xem da co Models/** chua
if ($content -match 'Models\\') {
    Write-Host "[INFO] Project da co Models files" -ForegroundColor Yellow
} else {
    Write-Host "[2] Them Models va DAO files vao project..." -ForegroundColor Yellow
    
    # Tim vi tri de chen (truoc tag </Project>)
    $insertPoint = $content.LastIndexOf('</Project>')
    
    # Tao ItemGroup moi
    $newItemGroup = @"

  <ItemGroup>
    <Compile Include="Models\*.cs" />
    <Compile Include="DAO\*.cs" />
  </ItemGroup>

"@
    
    # Chen vao
    $newContent = $content.Insert($insertPoint, $newItemGroup)
    
    # Luu file moi
    $newContent | Set-Content $projectPath -Encoding UTF8
    
    Write-Host "    OK - Da them Models va DAO vao project" -ForegroundColor Green
}

Write-Host ""
Write-Host "[3] Kiem tra files..." -ForegroundColor Yellow

# Liet ke files Models
Write-Host ""
Write-Host "Models files:" -ForegroundColor Cyan
Get-ChildItem "QuanLyQuanAn.DAL\Models\*.cs" | ForEach-Object {
    Write-Host "  + $($_.Name)" -ForegroundColor Green
}

# Liet ke files DAO
Write-Host ""
Write-Host "DAO files:" -ForegroundColor Cyan
Get-ChildItem "QuanLyQuanAn.DAL\DAO\*.cs" | ForEach-Object {
    Write-Host "  + $($_.Name)" -ForegroundColor Green
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "HOAN THANH!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "BUOC TIEP THEO:" -ForegroundColor Yellow
Write-Host "  1. Mo Visual Studio" -ForegroundColor White
Write-Host "  2. Reload project QuanLyQuanAn.DAL" -ForegroundColor White
Write-Host "  3. Rebuild Solution (Ctrl + Shift + B)" -ForegroundColor White
Write-Host ""
Write-Host "Hoac chay lenh:" -ForegroundColor Yellow
Write-Host "  msbuild QuanLyQuanAn.sln /t:Rebuild /p:Configuration=Debug" -ForegroundColor Cyan
Write-Host ""
