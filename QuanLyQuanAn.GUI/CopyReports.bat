@echo off
REM Copy RDLC Report files to output directory
REM This script ensures report files are available at runtime

setlocal enabledelayedexpansion

set SOURCE_DIR=%~dp0Reports
set DEBUG_DEST=%~dp0bin\Debug\Reports
set RELEASE_DEST=%~dp0bin\Release\Reports

REM Create directories if they don't exist
if not exist "!DEBUG_DEST!" mkdir "!DEBUG_DEST!"
if not exist "!RELEASE_DEST!" mkdir "!RELEASE_DEST!"

REM Copy all RDLC files
for %%F in (!SOURCE_DIR!\*.rdlc) do (
    echo Copying %%~nxF to Debug...
    copy "%%F" "!DEBUG_DEST!\" /Y >nul
    echo Copying %%~nxF to Release...
    copy "%%F" "!RELEASE_DEST!\" /Y >nul
)

echo Reports copied successfully!
