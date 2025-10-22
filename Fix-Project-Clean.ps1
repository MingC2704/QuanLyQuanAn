# Fix Project File - Remove ALL FormBaoCaoHoaDon references
$projectFile = "C:\Users\HP\Source\Repos\QuanLyQuanAn\QuanLyQuanAn.GUI\QuanLyQuanAn.GUI.csproj"

Write-Host "Reading project file..." -ForegroundColor Yellow
$content = Get-Content $projectFile

Write-Host "Removing old FormBaoCaoHoaDon references..." -ForegroundColor Yellow
$newContent = $content | Where-Object { $_ -notmatch "FormBaoCaoHoaDon" }

Write-Host "Saving project file..." -ForegroundColor Yellow
$newContent | Set-Content $projectFile -Encoding UTF8

Write-Host ""
Write-Host "Done! All FormBaoCaoHoaDon references removed." -ForegroundColor Green
Write-Host ""
Write-Host "Checking..." -ForegroundColor Cyan
$check = Get-Content $projectFile | Select-String "FormBaoCaoHoaDon"
if ($check) {
    Write-Host "WARNING: Still found references:" -ForegroundColor Red
    $check
} else {
    Write-Host "OK: No more FormBaoCaoHoaDon references!" -ForegroundColor Green
}
