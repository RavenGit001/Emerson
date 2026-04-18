@echo off
title Agent App Launcher

echo =====================================
echo   Starting Agent Web Application
echo =====================================

echo.
echo Starting Backend API...
start "Backend API" cmd /k "cd /d C:\Users\Raven\source\repos\Agent Web App && dotnet run --launch-profile https"

timeout /t 5 /nobreak > nul

echo.
echo Starting Blazor Frontend...
start "Blazor UI" cmd /k "cd /d C:\Users\Raven\source\repos\Agent UI && dotnet run --launch-profile https"

timeout /t 5 /nobreak > nul

echo.
echo Opening Chrome directly...

start "" "C:\Program Files\Google\Chrome\Application\chrome.exe" --profile-directory="Default" https://localhost:7080/agency

echo.
echo =====================================
echo   Application is running
echo =====================================
pause