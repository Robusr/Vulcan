@echo off
setlocal EnableExtensions
cd /d "%~dp0"

rem Self-elevate: if not already admin, relaunch via PowerShell.
net session >nul 2>&1
if not errorlevel 1 goto :elevated

echo [Vulcan] Requesting administrator privileges...
set "ARGS=%*"
if not defined ARGS goto :elevate_plain
powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -ArgumentList '%ARGS%' -Verb RunAs"
exit /b %errorlevel%

:elevate_plain
powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
exit /b %errorlevel%

:elevated

set "QUIET=0"
if /I "%~1"=="/quiet" set "QUIET=1"

tasklist /FI "IMAGENAME eq SLDWORKS.exe" 2>nul | find /I "SLDWORKS.exe" >nul
if not errorlevel 1 (
  echo [Vulcan] Please close SolidWorks before installing Vulcan.
  if not "%QUIET%"=="1" pause
  exit /b 3
)

if not exist "%~dp0Vulcan.SolidWorksClient.dll" (
  echo [Vulcan] Vulcan.SolidWorksClient.dll not found.
  if not "%QUIET%"=="1" pause
  exit /b 1
)

if not exist "%~dp0RegAsm.exe" (
  echo [Vulcan] RegAsm.exe not found.
  if not "%QUIET%"=="1" pause
  exit /b 1
)

echo [Vulcan] Registering add-in...
"%~dp0RegAsm.exe" "%~dp0Vulcan.SolidWorksClient.dll" /codebase
if errorlevel 1 (
  echo [Vulcan] Registration failed.
  if not "%QUIET%"=="1" pause
  exit /b 1
)

rem SolidWorks 2025 resolves the add-in through its versioned InprocServer32
rem subkey, which RegAsm leaves without a CodeBase. Copy it there so the CLR
rem can find the assembly after every version bump.
echo [Vulcan] Patching versioned COM registration...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$dll='%~dp0Vulcan.SolidWorksClient.dll'; $ver=([Reflection.AssemblyName]::GetAssemblyName($dll)).Version.ToString(); $base='Registry::HKEY_CLASSES_ROOT\CLSID\{03D4BCE0-7A21-4660-82A1-4CEEF0FBD651}\InprocServer32'; $cb=(Get-ItemProperty -Path $base).CodeBase; if($cb){ Get-ChildItem -Path $base | Where-Object { $_.PSChildName -match '^\d+\.\d+\.\d+\.\d+$' -and $_.PSChildName -ne $ver } | ForEach-Object { Remove-Item $_.PSPath -Recurse -Force }; New-Item -Path ($base+'\'+$ver) -Force | Out-Null; Set-ItemProperty -Path ($base+'\'+$ver) -Name CodeBase -Value $cb; Write-Host ('Patched CodeBase for '+$ver) } else { Write-Host 'Default CodeBase missing' }"

echo [Vulcan] Add-in registered. Restart SolidWorks.
if not "%QUIET%"=="1" pause
exit /b 0
