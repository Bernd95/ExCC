# Nutzung von ExCC

> Diese Anleitung beschreibt den vorgesehenen Funktionsumfang von ExCC. Einzelne Funktionen können im aktuellen Entwicklungsstand noch nicht verfügbar sein.

## Voraussetzungen

- Windows 11
- Microsoft Excel ist installiert, da ExCC Excel per COM steuert.
- Die EXE liegt in einem Verzeichnis, in dem Einstellungen gespeichert werden dürfen.

## Start und Einstellungen

Starte die ExCC-EXE. Beim ersten Start legt die Anwendung die Datei `config.json` im selben Verzeichnis wie die EXE an. Diese Datei enthält die Einstellungen und wird beim Beenden aktualisiert.

Das Kalenderjahr wird bei jedem Start auf das aktuelle Jahr gesetzt. Zulässig sind Jahre von 1900 bis 2100. Wähle außerdem ein Bundesland, eine Spaltenbreite, Farben für Wochenenden und Feiertage sowie die Seitenränder in Zentimetern. Bei einer neuen Konfiguration beträgt die voreingestellte Spaltenbreite 23; bereits gespeicherte Werte bleiben bei einem Update erhalten.

Die verfügbaren Bundesländer sind Baden-Württemberg, Bayern, Berlin, Brandenburg, Bremen, Hamburg, Hessen, Mecklenburg-Vorpommern, Niedersachsen, Nordrhein-Westfalen, Rheinland-Pfalz, Saarland, Sachsen, Sachsen-Anhalt, Schleswig-Holstein und Thüringen.

Die Sprache ist standardmäßig Deutsch (`de-DE`). Logging ist standardmäßig deaktiviert. Um es einzuschalten, ändere in `config.json` den Wert `logging.enabled` auf `true`. Bei aktiviertem Logging schreibt ExCC Start und Ende, wichtige Aktionen sowie Fehler in `ExCC.log` im Verzeichnis der EXE. Kalenderinhalte werden nicht protokolliert. Die Logdatei wird bei 1 MB rotiert; es werden bis zu drei Sicherungsdateien aufbewahrt.

## Kalender erstellen

1. Stelle die gewünschten Kalenderoptionen ein.
2. Klicke auf **Erstellen**.
3. ExCC erstellt den Kalender in Excel. Excel bleibt geöffnet; speichere die Arbeitsmappe dort über die üblichen Excel-Funktionen und wähle dabei Speicherort und Dateinamen.

ExCC bleibt nach erfolgreicher Erstellung geöffnet. Du kannst die Einstellungen ändern und weitere Kalender erstellen.

Die Kalender-Tageszeilen verwenden die Standard-Zeilenhöhe von Excel. Beim Drucken wird der Kalender horizontal und vertikal auf der Seite zentriert und standardmäßig im Querformat ausgegeben. Die Ausrichtung kannst du in Excel ändern; Papierformat und Skalierung legst du dort ebenfalls fest.

Der Kalender enthält die gesetzlichen Feiertage des ausgewählten Bundeslands. Feiertage, die nur in einem Teil des Bundeslands gelten, werden mit ihrem Namen in Klammern angegeben. Kalenderwochen werden nach ISO 8601 berechnet und in eckigen Klammern angezeigt.

## Einstellungen und Fehler

Die Konfiguration `config.json` liegt immer neben der EXE. Ist sie ungültig oder ihre Version wird nicht unterstützt, zeigt ExCC eine Fehlermeldung an und verwendet anschließend Standardwerte.

Kann Excel nicht gestartet oder gesteuert werden oder schlägt die Erstellung fehl, zeigt ExCC eine verständliche Fehlermeldung an. Nach Bestätigung bleibt die Anwendung geöffnet.

Beim Beenden speichert ExCC die Einstellungen. Kann die Konfiguration nicht gespeichert werden, wird eine Fehlermeldung angezeigt. Nach Bestätigung wird die Anwendung geschlossen.

Über **Dokumentation** wird diese Anleitung innerhalb der Anwendung angezeigt.

Über **Info** werden Programmname, Version, Lizenz, Autor und Support-Adresse jeweils in einer eigenen Zeile angezeigt. Bis eine echte Support-Adresse feststeht, wird `support@example.invalid` als Platzhalter verwendet.