@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
set "LOG=%~dp0windows_lauf.txt"

> "%LOG%" echo Mountain Master, Schritt S6, Oberflaeche, Lauf vom %date% um %time%
>> "%LOG%" echo Rechner %COMPUTERNAME%
>> "%LOG%" ver

echo.
echo  Mountain Master, Schritt S6, Oberflaeche
echo  Alles, was passiert, steht danach in der Datei windows_lauf.txt (hier im Ordner spiel).
echo  Beim allerersten Mal braucht das Bauen Internet, weil ein kleines Paket von Microsoft geholt wird.
echo.

where dotnet >nul 2>nul
if errorlevel 1 goto ohnedotnet
dotnet --list-sdks | findstr /b "10\." >nul
if errorlevel 1 goto ohnedotnet

echo  [1 von 3] Alles bauen ...
>> "%LOG%" echo.
>> "%LOG%" echo ==== 1. Bauen ====
dotnet build "%~dp0MountainMaster.slnx" -c Release -nologo -v minimal >> "%LOG%" 2>&1
if errorlevel 1 goto bauenfehler
echo      fertig

echo  [2 von 3] Pruefungen und Vergleich Python gegen C# (dauert etwa eine halbe Minute) ...
>> "%LOG%" echo.
>> "%LOG%" echo ==== 2. Pruefungen und Probenvergleich ====
dotnet "%~dp0kern.tests\bin\Release\net10.0\MountainMaster.Tests.dll" alles --repo "%~dp0.." >> "%LOG%" 2>&1
if errorlevel 1 (
  echo      ROT, nicht alles ist gruen. Das Fenster oeffnet trotzdem, Details stehen in windows_lauf.txt
) else (
  echo      alles gruen
)

echo  [3 von 3] Fenster oeffnen. Zum Beenden das Fenster schliessen.
>> "%LOG%" echo.
>> "%LOG%" echo ==== 3. Fenster ====
start "" /wait "%~dp0fenster\bin\Release\net10.0-windows\MountainMaster.exe" --repo "%~dp0.."

>> "%LOG%" echo.
>> "%LOG%" echo ==== Ende des Laufs, %date% um %time% ====
echo.
echo  Fertig. Bitte die Datei windows_lauf.txt (Ordner spiel) an Claude zurueckgeben.
goto ende

:ohnedotnet
>> "%LOG%" echo ROT: .NET 10 SDK nicht gefunden
echo.
echo  Dafuer fehlt .NET 10 (SDK). Es ist kostenlos. Einmal installieren, dann start.bat noch einmal doppelklicken.
echo  Am einfachsten in einer Eingabeaufforderung   winget install Microsoft.DotNet.SDK.10
echo  oder von  https://dotnet.microsoft.com/download/dotnet/10.0
goto ende

:bauenfehler
>> "%LOG%" echo ROT: Bauen ist fehlgeschlagen
echo.
echo  Das Bauen ist fehlgeschlagen. Details stehen in windows_lauf.txt.
goto ende

:ende
echo.
pause
endlocal
