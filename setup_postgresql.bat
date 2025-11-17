@echo off
title PostgreSQL Kurulum
echo.
echo =====================================
echo   POSTGRESQL KURULUM
echo =====================================
echo.

echo 1. PostgreSQL indiriliyor ve kuruluyor...
echo Winget ile PostgreSQL kuruluyor...

winget install PostgreSQL.PostgreSQL

echo.
echo 2. PostgreSQL servisi baslatiliyor...
net start postgresql-x64-15

echo.
echo 3. Veritabani olusturuluyor...
echo Lutfen PostgreSQL kurulumunda belirlediginiz sifreyi girin.

psql -U postgres -c "CREATE DATABASE \"MuhasebeDB\";"

echo.
echo 4. Kurulum tamamlandi!
echo.
echo Veritabani bilgileri:
echo - Host: localhost
echo - Port: 5432
echo - Database: MuhasebeDB
echo - Username: postgres
echo - Password: [kurulum sirasinda belirlediginiz sifre]
echo.

pause