@echo off
title PropertyAPI Demo - Ejecucion Completa
echo ====================================
echo      PROPERTYAPI - DEMO COMPLETO
echo ====================================

#echo Paso 1: Configurando MongoDB...
cd MongoDB-Scripts
call setup-and-seed.bat
cd ..

echo.
echo Paso 2: Ejecutando la API...
echo.
echo La API se iniciara en:
echo   - HTTP:  http://localhost:5135
echo.
echo Presiona Ctrl+C para detener la API
echo.

dotnet run