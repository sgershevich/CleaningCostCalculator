@echo off
cd /d "%~dp0"
"C:\Program Files\dotnet\dotnet.exe" pack src\CleaningCostCalculator -c Release -o artifacts
