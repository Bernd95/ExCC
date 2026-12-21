# Projekt-Anweisungen für KI-Assistenz (WPF, Windows 11, portabel)

## Zielbild & Tech-Stack
- **Ziel:** Kleines, portables Windows-11-Desktop-Programm als **einzelne EXE-Datei**.
- **Technologie:** C# mit **WPF** und **.NET 10 (LTS)**.
- **Keine Zusatzinstallationen:** Auslieferung als `self-contained` Single-File-Publish (`win-x64`). Keine externen Runtimes, keine Datenbank-Server, keine Installer.

## Konfiguration & Dateipfade (sehr wichtig)
- Die Konfigurationsdatei heißt `config.json` und liegt **immer im selben Verzeichnis wie die EXE** (`AppContext.BaseDirectory`), nicht in `%AppData%` oder `Environment.CurrentDirectory`.
- Beim Programmstart:
  1. Prüfe, ob Schreibrechte im EXE-Verzeichnis vorhanden sind (z. B. durch Schreibversuch einer temporären Datei oder direktes Erstellen/Prüfen von `config.json`).
  2. Wenn **keine Schreibrechte** bestehen (`UnauthorizedAccessException` / `IOException`): Zeige eine klare, verständliche `MessageBox` auf Deutsch an, dass Einstellungen in diesem Verzeichnis nicht gespeichert werden können, und verhindere stumme Abstürze.
  3. Wenn `config.json` **nicht existiert**, erstelle sie automatisch mit sinnvollen Standardwerten (gemäß `config.example.json`).
- Nutze `System.Text.Json` für Lesen und Schreiben (`WriteIndented = true`).

## Architektur & Code-Stil
- Halte XAML-Oberfläche (`.xaml`) und Logik sauber getrennt (leichtgewichtiges MVVM oder klar strukturierte Service-Klassen).
- Nutze sprechende Namen (englisch im Code, deutsche UI-Texte für den Anwender).
- Fehlerbehandlung: Keine unauffälligen `catch {}`-Blöcke. Relevante Fehler für den Anwender verständlich per Dialog melden.
- Füge keine unnötigen NuGet-Pakete hinzu, wenn .NET/WPF die Funktion bereits mitbringt.

## Publish-Befehl (Referenz)
```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true