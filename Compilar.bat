@echo off
setlocal

cd /d "%~dp0"

title Presencia - Standalone Windows x64

echo ============================================
echo  Presencia - Standalone Windows x64
echo ============================================
echo.

set "DOTNET_CLI_TELEMETRY_OPTOUT=1"

echo [1/3] Limpiando compilaciones anteriores...

if exist "bin" rmdir /s /q "bin"
if exist "obj" rmdir /s /q "obj"
if exist "publish\win-x64" rmdir /s /q "publish\win-x64"

echo.
echo [2/3] Publicando aplicacion...

dotnet publish Presencia.csproj ^
 -c Release ^
 -r win-x64 ^
 --self-contained true ^
 -p:PublishSingleFile=true ^
 -p:EnableCompressionInSingleFile=false ^
 -p:DebugType=none ^
 -p:DebugSymbols=false ^
 -o "%~dp0publish\win-x64"

if errorlevel 1 goto ERROR

echo.
echo [3/3] Comprobando ejecutable...

if not exist "publish\win-x64\Presencia.exe" goto ERROR

echo.
echo ============================================
echo  PUBLICACION COMPLETADA CORRECTAMENTE
echo ============================================
echo.
echo Ejecutable:
echo %~dp0publish\win-x64\Presencia.exe
echo.

pause
exit /b 0

:ERROR
echo.
echo ERROR: La compilacion o publicacion ha fallado.
pause
exit /b 1