@echo off
echo ====================================
echo    CONFIGURACION MONGODB - PROPERTYAPI
echo ====================================

echo Verificando MongoDB...
mongosh --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: MongoDB no esta instalado o no esta en el PATH
    echo Instala MongoDB desde: https://www.mongodb.com/try/download/community
    pause
    exit /b 1
)

echo.
echo Iniciando configuracion de la base de datos...
echo.


echo 1. Creando base de datos y colecciones...
mongosh use PropertyDB; --file setup-database.js

echo.
echo 2. Insertando datos de demo...
mongosh use PropertyDB; --file insert-sample-data.js

echo.
echo ✅ Configuracion completada!
echo.
echo 📍 Datos de conexion:
echo    Base de datos: PropertyDB
echo    Colecciones: owners, properties
echo.
pause