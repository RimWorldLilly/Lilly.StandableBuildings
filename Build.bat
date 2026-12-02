@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: .NET SDK 10 is required.
    exit /b 1
)

dotnet --list-sdks | findstr /b "10." >nul
if errorlevel 1 (
    echo ERROR: .NET SDK 10 is required.
    exit /b 1
)

dotnet build "Mod\Mod.csproj" --configuration Release --nologo /p:GameRoot="..\.." /p:HarmonyPath="..\..\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"
exit /b %ERRORLEVEL%
