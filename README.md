# ExCC
Excel Calendar Creator: Application to create a calendar in Excel

ExCC erstellt für ein ausgewähltes Jahr einen Kalender in Microsoft Excel. Dabei berücksichtigt die Anwendung die gesetzlichen Feiertage des gewählten Bundeslands und kann Wochenenden und Feiertage farblich hervorheben. Jahr, Bundesland und Layout lassen sich vorab einstellen. Den fertigen Kalender kannst du anschließend in Excel speichern.

## Motivation

Für die Erstellung der Applikation gibt es zwei Auslöser. Zum einen benutze ich seit vielen Jahren die Applikation Calendar2Excel von Nohman Shamshad. Leider wird sie nicht mehr gepflegt und funktioniert seit einiger Zeit auf meinem beruflichen PC nicht mehr. Zum anderen brauchte ich ein kleines Projekt, um KI-unterstützte Programmierung zu erproben. Tatsächlich habe ich keine Zeile Code selbst geschrieben.

## Lizenz & Namensschutz
Der Quellcode steht unter der [MIT-Lizenz](LICENSE).  
Für die Namen **„ExCC“** und **„Excel Calendar Creator“** gilt unsere [Markenrichtlinie](TRADEMARK.md) – wenn du veränderte Versionen oder Forks veröffentlichst, verwende bitte einen anderen Namen.

## Portable Windows-Version erstellen

Führe im Projektstamm `.\publish.ps1` aus. Die eigenständige Single-File-EXE wird unter `dist\win-x64\ExCC.exe` erstellt; zusätzlich erzeugt das Skript `dist\win-x64\ExCC-win-x64.zip`, das die EXE für den Upload als GitHub-Release-Asset enthält. Verwende die EXE oder das ZIP aus `dist` zur portablen Verteilung; `src\bin\Release\net11.0-windows\win-x64\ExCC.exe` ist nur der normale Build-Apphost und nicht die vollständige portable Anwendung.

Microsoft Excel muss auf dem Zielrechner installiert sein. ExCC benötigt Schreibrechte im Verzeichnis der EXE, um dort `config.json` und gegebenenfalls die Logdatei abzulegen.
