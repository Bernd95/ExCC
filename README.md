# ExCC
Excel Calendar Creator: Application to create a calendar in Excel

ExCC erstellt für ein ausgewähltes Jahr einen Kalender in Microsoft Excel. Dabei berücksichtigt die Anwendung die gesetzlichen Feiertage des gewählten Bundeslands und kann Wochenenden und Feiertage farblich hervorheben. Jahr, Bundesland und Layout lassen sich vorab einstellen. Den fertigen Kalender kannst du anschließend in Excel speichern.

## Lizenz & Namensschutz
Der Quellcode steht unter der [MIT-Lizenz](LICENSE).  
Für die Namen **„ExCC“** und **„Excel Calendar Creator“** gilt unsere [Markenrichtlinie](TRADEMARK.md) – wenn du veränderte Versionen oder Forks veröffentlichst, verwende bitte einen anderen Namen.

## Portable Windows-Version erstellen

Führe im Projektstamm `.\publish.ps1` aus. Die eigenständige Single-File-EXE wird unter `dist\win-x64\ExCC.exe` erstellt. Verwende diese Datei zur portablen Ausführung; `src\bin\Release\net11.0-windows\win-x64\ExCC.exe` ist nur der normale Build-Apphost und nicht die vollständige portable Anwendung.

Microsoft Excel muss auf dem Zielrechner installiert sein. ExCC benötigt Schreibrechte im Verzeichnis der EXE, um dort `config.json` und gegebenenfalls die Logdatei abzulegen.
