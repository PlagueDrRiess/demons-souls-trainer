@echo off
rem Builds the trainer with the C# compiler that comes with Windows (.NET Framework 4). Nothing to install.
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
"%CSC%" /nologo /target:winexe /platform:x64 /optimize+ /debug- /win32manifest:app.manifest /win32icon:icon.ico /resource:icon.ico,icon.ico /resource:items.txt,items.txt /resource:vgmstream.zip,vgmstream.zip /r:System.Windows.Forms.dll,System.Drawing.dll,System.IO.Compression.dll "/out:Demons Souls Trainer.exe" Main.cs Game.cs Theme.cs
if errorlevel 1 (echo Build failed.) else (echo Built "Demons Souls Trainer.exe")
