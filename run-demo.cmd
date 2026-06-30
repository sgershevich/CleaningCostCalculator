@echo off
cd /d "%~dp0"
"C:\Program Files\dotnet\dotnet.exe" run --project demo\CleaningCostCalculator.Demo --urls "http://127.0.0.1:5123"
