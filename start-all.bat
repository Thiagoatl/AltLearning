@echo off
chcp 65001 >nul
echo ======================================================
echo   Iniciando ecossistema AltLearning + AltPay
echo ======================================================
echo.

set "ROOT_DIR=%~dp0"

echo [1/4] Iniciando AltLearning API (http://localhost:5050)...
start "AltLearning API (5050)" cmd /k "cd /d "%ROOT_DIR%" && dotnet run --project backend\AltLearning.Api\AltLearning.Api.csproj"

echo [2/4] Iniciando AltPay API (http://localhost:5070)...
start "AltPay API (5070)" cmd /k "cd /d C:\Desenvolvimento\AltPay && dotnet run --project backend\AltPay.Api\AltPay.Api.csproj"

echo [3/4] Iniciando AltLearning Web (http://localhost:5173)...
start "AltLearning Web (5173)" cmd /k "cd /d "%ROOT_DIR%frontend\altlearning-web" && npm.cmd run dev"

echo [4/4] Iniciando AltPay Dashboard (http://localhost:5174)...
start "AltPay Dashboard (5174)" cmd /k "cd /d C:\Desenvolvimento\AltPay\frontend\altpay-web && npm.cmd run dev"

echo.
echo Aguardando 8 segundos para os servidores subirem...
timeout /t 8 /nobreak >nul

start "" "http://localhost:5173"
start "" "http://localhost:5174"

echo.
echo Tudo iniciado!
echo - AltLearning: http://localhost:5173
echo - AltPay:      http://localhost:5174
echo.
pause
