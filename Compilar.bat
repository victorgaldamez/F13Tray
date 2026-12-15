@echo off
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Necesitas instalar el SDK de .NET 8 desde https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
dotnet publish F13Tray.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o "%~dp0publicado"
if errorlevel 1 (
  echo Error al compilar.
  pause
  exit /b 1
)
echo.
echo Ejecutable creado en: publicado\F13Tray.exe
pause
