@echo off
chcp 65001 >nul
echo.
echo ========================================
echo CAI DAT REPORTVIEWER CHO .NET FX 4.7.2
echo ========================================
echo.

cd /d "C:\Users\HP\Source\Repos\QuanLyQuanAn\QuanLyQuanAn.GUI"

echo [1/2] Cai dat Microsoft.ReportingServices.ReportViewerControl.Winforms...
nuget install Microsoft.ReportingServices.ReportViewerControl.Winforms -Version 140.1000.523 -OutputDirectory packages

echo.
echo [2/2] Cap nhat packages.config...
if not exist "packages.config" (
    echo ^<?xml version="1.0" encoding="utf-8"?^> > packages.config
    echo ^<packages^> >> packages.config
    echo ^</packages^> >> packages.config
)

echo.
echo ========================================
echo [OK] HOAN THANH!
echo ========================================
echo.
echo Tiep theo:
echo  1. Mo Visual Studio
echo  2. Solution Explorer ^> Chuot phai References
echo  3. Add Reference ^> Browse
echo  4. Chon: packages\Microsoft.ReportingServices.ReportViewerControl.Winforms.140.1000.523\lib\net40\Microsoft.ReportViewer.WinForms.dll
echo  5. Add vao project
echo.

pause
