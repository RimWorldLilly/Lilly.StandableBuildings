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

rem Resolve paths from this script's directory, not the project file's directory.
for %%I in ("%~dp0..\..") do set "GAME_ROOT=%%~fI"
for %%I in ("%~dp0..\..\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll") do set "HARMONY_PATH=%%~fI"

dotnet build "Mod\Mod.csproj" --configuration Release --nologo /p:GameRoot="%GAME_ROOT%" /p:HarmonyPath="%HARMONY_PATH%"
exit /b %ERRORLEVEL%
