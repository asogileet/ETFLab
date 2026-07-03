@echo off
setlocal EnableDelayedExpansion

echo Stopping services used for local debugging...

call :kill_port 3000 Frontend
call :kill_port 5000 Backend

echo.
echo Done.
exit /b 0

:kill_port
set "PORT=%~1"
set "NAME=%~2"
set "FOUND=0"

for /f "tokens=5" %%P in ('netstat -ano ^| findstr /R /C:":%PORT% .*LISTENING"') do (
    set "FOUND=1"
    echo Killing !NAME! process PID %%P on port !PORT! ...
    taskkill /PID %%P /F >nul 2>&1
)

if "!FOUND!"=="0" (
    echo No listening process found on port !PORT! for !NAME!.
)

exit /b 0
