# Projekt-Anweisungen für KI-Assistenz (WPF, Windows 11, portabel)

## Zielbild & Tech-Stack
- **Ziel:** Kleines, portables Windows-11-Desktop-Programm als **einzelne EXE-Datei**.
- **Technologie:** C# mit **WPF** und **.NET 11**.
- **Keine Zusatzinstallationen:** Auslieferung als `self-contained` Single-File-Publish (`win-x64`). Keine externen Runtimes, keine Datenbank-Server, keine Installer.

## Konfiguration & Dateipfade (sehr wichtig)
- Die Konfigurationsdatei heißt `ExCC.cfg` und liegt **immer im selben Verzeichnis wie die EXE**. Ihr Inhalt ist JSON und wird mit `System.Text.Json` verarbeitet. Ermittele dieses Verzeichnis über `Environment.ProcessPath`; verwende `AppContext.BaseDirectory` nur als Fallback, da die vollständige WPF-Single-File-Self-Extraction ein temporäres Extraktionsverzeichnis als Basis setzen kann. Verwende weder `%AppData%` noch `Environment.CurrentDirectory`.
- Beim Programmstart:
  1. Prüfe, ob Schreibrechte im EXE-Verzeichnis vorhanden sind (z. B. durch Schreibversuch einer temporären Datei oder direktes Erstellen/Prüfen von `ExCC.cfg`).
  2. Wenn **keine Schreibrechte** bestehen (`UnauthorizedAccessException` / `IOException`): Zeige eine klare, verständliche `MessageBox` auf Deutsch an, dass Einstellungen in diesem Verzeichnis nicht gespeichert werden können, und verhindere stumme Abstürze.
  3. Wenn `ExCC.cfg` **nicht existiert**, erstelle sie automatisch mit sinnvollen Standardwerten.
- Nutze `System.Text.Json` für Lesen und Schreiben (`WriteIndented = true`).

## Architektur & Code-Stil
- Halte XAML-Oberfläche (`.xaml`) und Logik sauber getrennt (leichtgewichtiges MVVM oder klar strukturierte Service-Klassen).
- Nutze sprechende Namen (englisch im Code, deutsche UI-Texte für den Anwender).
- Fehlerbehandlung: Keine unauffälligen `catch {}`-Blöcke. Relevante Fehler für den Anwender verständlich per Dialog melden.
- Füge keine unnötigen NuGet-Pakete hinzu, wenn .NET/WPF die Funktion bereits mitbringt.

## Portable Single-File-Version erstellen
```powershell
.\publish.ps1
```
Die fertige portable EXE liegt unter `dist\win-x64\ExCC.exe`; das Publish-Skript erzeugt daneben `dist\win-x64\ExCC-win-x64.zip` für GitHub-Releases. Nicht die normale Build-Ausgabe unter `src\bin` verteilen.
Für VS Code/C# Dev Kit die Root-Solution `ExCC.sln` laden; sie enthält nur das App- und Testprojekt, nicht die kurzlebigen WPF-Zwischenprojekte.