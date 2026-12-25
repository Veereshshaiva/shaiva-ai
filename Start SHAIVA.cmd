@echo off
rem Opens SHAIVA. If it is already open, this brings its cockpit back.
cd /d "%~dp0"
if not exist "dist\v2\ShaivaSpatial.exe" (echo SHAIVA is not built yet. Run setup.ps1 first. & pause & exit /b 1)
tasklist /fi "imagename eq Shaiva.exe" | find /i "Shaiva.exe" >nul && "dist\app\shaiva-cli.exe" quit >nul
start "" "dist\v2\ShaivaSpatial.exe"
