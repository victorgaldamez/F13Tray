@echo off
setlocal
cd /d "%~dp0"
set "PROJECT=%~dp0\F13Tray.csproj"
set "OUTPUT=%~dp0publish\win-x64"

echo ============================================
echo  F13Tray - Compilacion .NET 11 Windows x64
echo ============================================
where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: No se encuentra dotnet. Instala el SDK de .NET 11.
    pause
    exit /b 1
)
if not exist "%PROJECT%" (
    echo ERROR: No se encuentra "%PROJECT%"
    pause
    exit /b 1
)
dotnet publish "%PROJECT%" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o "%OUTPUT%"
if errorlevel 1 (
    echo ERROR: La compilacion o publicacion ha fallado.
    pause
    exit /b 1
)
echo.
echo PUBLICACION COMPLETADA: "%OUTPUT%\F13Tray.exe"
pause
endlocal
