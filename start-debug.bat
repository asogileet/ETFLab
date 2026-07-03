@echo off
setlocal

set "ROOT=%~dp0"
set "BACKEND_DIR=%ROOT%backend\EtfLab.Api"
set "FRONTEND_DIR=%ROOT%frontend"

if not exist "%BACKEND_DIR%" (
    echo [ERROR] Backend folder not found: %BACKEND_DIR%
    exit /b 1
)

if not exist "%FRONTEND_DIR%" (
    echo [ERROR] Frontend folder not found: %FRONTEND_DIR%
    exit /b 1
)

echo Starting backend at http://localhost:5000 ...
start "ETF Lab Backend" cmd /k "cd /d ""%BACKEND_DIR%"" && dotnet restore && dotnet run --urls http://localhost:5000"

echo Starting frontend at http://localhost:3000 ...
start "ETF Lab Frontend" cmd /k "cd /d ""%FRONTEND_DIR%"" && npm install && npm run dev"

echo.
echo Both services are starting in separate windows.
echo Frontend: http://localhost:3000
echo Backend : http://localhost:5000
echo.
echo Close this window after both terminals are up.
