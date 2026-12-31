@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.0.62f1\Editor\Unity.exe"
if not "%~1"=="" set "EDITOR=%~1"
if not exist "%EDITOR%" (
  echo Unity 6000.0.62f1 not found. Drag Unity.exe onto MakeWindows.cmd.
  goto fail
)
if not exist "Assets\Editor\LighthouseLevel.cs" goto fail
if exist "Assets\Generated\Breakwater.unity" (
  echo This rebuild replaces the generated scene. Save custom changes outside Assets\Generated first.
  choice /C YN /M "Rebuild Breakwater"
  if errorlevel 2 goto fail
)
echo Close this project in Unity before building. First import may take several minutes.
start "" /wait "%EDITOR%" -batchmode -quit -nographics -projectPath "%CD%" -buildTarget Win64 -executeMethod LighthouseLevel.BuildWindows -logFile "%CD%\BuildWindows.log"
if errorlevel 1 goto fail
if not exist "build\Windows\Lighthouse.exe" goto fail
if not exist "build\Windows\UnityPlayer.dll" goto fail
if not exist "build\Windows\Lighthouse_Data\level0" goto fail
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; Get-ChildItem -LiteralPath 'build\Windows' | Where-Object { $_.Name -notlike '*DontShipItWithYourGame*' } | Compress-Archive -DestinationPath 'build\Lighthouse-Windows-x64.zip' -Force"
if errorlevel 1 goto fail
echo Ready: build\Lighthouse-Windows-x64.zip
start "" explorer.exe "%CD%\build"
popd
exit /b 0
:fail
echo Build not completed. If Unity ran, see BuildWindows.log.
popd
pause
exit /b 1
