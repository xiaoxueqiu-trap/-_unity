@echo off
set SLN=
for %%F in ("%~dp0..\*.sln") do set SLN=%%~fF
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0fix_sln.ps1" "%SLN%"
set DEV=C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe
if not exist "%DEV%" set DEV=C:\Program Files (x86)\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe
start "" "%DEV%" %*