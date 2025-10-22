# Fix Project File - Remove old FormBaoCaoHoaDon references
$projectFile = "C:\Users\HP\Source\Repos\QuanLyQuanAn\QuanLyQuanAn.GUI\QuanLyQuanAn.GUI.csproj"

Write-Host "Fixing project file..." -ForegroundColor Yellow

# Read content
$content = Get-Content $projectFile -Raw

# Remove old FormBaoCaoHoaDon references
$content = $content -replace '<Compile Include="FormBaoCaoHoaDon\.cs"[^>]*>(\s*<SubType>Form</SubType>\s*)?</Compile>', ''
$content = $content -replace '<Compile Include="FormBaoCaoHoaDon\.Designer\.cs"[^>]*>(\s*<DependentUpon>FormBaoCaoHoaDon\.cs</DependentUpon>\s*)?</Compile>', ''
$content = $content -replace '<EmbeddedResource Include="FormBaoCaoHoaDon\.resx"[^>]*>(\s*<DependentUpon>FormBaoCaoHoaDon\.cs</DependentUpon>\s*)?</EmbeddedResource>', ''

# Clean up empty lines
$content = $content -replace '(?m)^\s*[\r\n]+', "`r`n"

# Save
Set-Content $projectFile $content -Encoding UTF8

Write-Host "Done! Project file fixed." -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Close Visual Studio if open"
Write-Host "2. Reopen solution"
Write-Host "3. Right-click QuanLyQuanAn.GUI -> Reload Project"
Write-Host "4. Rebuild Solution (Ctrl+Shift+B)"
