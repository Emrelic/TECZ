@echo off
title Muhasebe App - Calistir
echo.
echo =====================================
echo   MUHASEBE BILANSO SISTEMI
echo =====================================
echo.

echo 1. .NET SDK kontrol ediliyor...

REM Oncelikle kurulu olan .NET'i bul
set DOTNET_PATH=""
if exist "C:\Users\emrem\.dotnet\dotnet.exe" (
    set DOTNET_PATH="C:\Users\emrem\.dotnet\dotnet.exe"
    echo .NET 8 SDK bulundu: %DOTNET_PATH%
    goto :dotnet_found
)

where dotnet >nul 2>nul
if %errorlevel% equ 0 (
    set DOTNET_PATH=dotnet
    echo .NET SDK sistem PATH'inde bulundu
    goto :dotnet_found
)

echo HATA: .NET 8 SDK bulunamadi!
echo.
echo .NET 8 SDK kurmak icin asagidaki komutu calistirir misiniz?
echo.
echo    powershell -Command "Invoke-WebRequest -Uri 'https://dot.net/v1/dotnet-install.ps1' -OutFile 'dotnet-install.ps1'; .\dotnet-install.ps1 -Channel 8.0 -InstallDir 'C:\Users\emrem\.dotnet'"
echo.
pause
exit /b 1

:dotnet_found

echo 2. Proje derleniyor...
%DOTNET_PATH% build
if %errorlevel% neq 0 (
    echo HATA: Proje derlenemedi!
    pause
    exit /b 1
)

echo 3. PostgreSQL kontrol ediliyor...
echo Not: PostgreSQL localhost:5432'de calisir olmali
echo   Kullanici: postgres
echo   Sifre: postgres
echo   Veritabani: MuhasebeDB
echo.

echo 4. Uygulama baslatiliyor...
%DOTNET_PATH% run
if %errorlevel% neq 0 (
    echo HATA: Uygulama baslatilamadi!
    pause
    exit /b 1
)

pause