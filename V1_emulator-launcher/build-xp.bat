@echo off
setlocal
set "CSC4=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
set "REF2=%WINDIR%\Microsoft.NET\Framework\v2.0.50727"
if exist "%CSC4%" goto compile4
set "CSC2=%WINDIR%\Microsoft.NET\Framework\v2.0.50727\csc.exe"
if not exist "%CSC2%" goto no_compiler
"%CSC2%" /nologo /target:winexe /platform:x86 /optimize+ /out:RetroLauncher.exe /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll RetroLauncher.cs
if errorlevel 1 exit /b 1
goto success

:compile4
"%CSC4%" /nologo /noconfig /nostdlib /target:winexe /platform:x86 /optimize+ /out:RetroLauncherV1.exe /reference:"%REF2%\mscorlib.dll" /reference:"%REF2%\System.dll" /reference:"%REF2%\System.Drawing.dll" /reference:"%REF2%\System.Windows.Forms.dll" /reference:"%REF2%\System.Xml.dll" RetroLauncher.cs
if errorlevel 1 exit /b 1
goto success

:no_compiler
echo Compilateur .NET Framework 2.0 ou 4.0 introuvable.
exit /b 1

:success
echo Build termine : RetroLauncher.exe
endlocal
