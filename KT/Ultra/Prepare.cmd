@echo off
py -3 "%~dp0assemble.py"
if errorlevel 1 echo Check that Python 3 and its Windows launcher are installed.
pause
