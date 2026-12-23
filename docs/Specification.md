# Spezifikation: ExCC

## 1. Ziel und Rahmen

ExCC steht für „Excel Calendar Creator“ und ist eine kleine, portable Desktop-Anwendung für Windows 11. Die Anwendung erstellt mithilfe von Microsoft Excel einen Jahreskalender.

- **Technologie:** C# mit WPF und .NET 11.
- **Bereitstellung:** Self-contained Single-File-Publish für `win-x64`; es sollen keine zusätzlichen Runtimes, Installer, Datenbankserver oder sonstigen Installationen erforderlich sein. `publish.ps1` erstellt im Verzeichnis `dist\win-x64` neben der EXE ein ZIP-Archiv mit der EXE als Inhalt, das als GitHub-Release-Asset hochgeladen werden kann.
- **Excel-Anbindung:** ExCC steuert Microsoft Excel per COM. Microsoft Excel muss daher auf dem Rechner installiert sein.
- **Anwendungssymbol:** `docs/ExCC.ico` wird als Symbol der Windows-EXE eingebettet und bleibt in den Titelleisten des Haupt-, Info- und Dokumentationsfensters sichtbar. Die Grafik aus `docs/ExCC.png` wird zusätzlich im Hauptfenster rechts neben der Überschrift und im Info-Fenster links neben den fünf Informationszeilen angezeigt. Im Dokumentationsfenster gibt es keine zusätzliche Grafik im Fensterinhalt.
- **Sprache:** Die Benutzeroberfläche ist standardmäßig Deutsch. Die Anwendung soll grundsätzlich für weitere Sprachen ausgelegt sein.
- **Code-Stil:** Bezeichner im Code sind Englisch; Texte für Anwender sind Deutsch.
- XAML-Oberfläche und Logik sind sauber getrennt, beispielsweise durch leichtgewichtiges MVVM oder geeignete Service-Klassen.
- Fehler werden verständlich gemeldet; Fehler dürfen nicht stillschweigend verschluckt werden.

## 2. Einstellungen und Konfiguration

### 2.1 Speicherort und Format

- Die Konfigurationsdatei heißt `ExCC.cfg` und liegt immer im selben Verzeichnis wie die EXE. Ihr Inhalt bleibt JSON und wird mit `System.Text.Json` verarbeitet. Das EXE-Verzeichnis wird über `Environment.ProcessPath` ermittelt; `AppContext.BaseDirectory` dient als Fallback. Das ist nötig, weil WPF bei vollständiger Single-File-Self-Extraction `AppContext.BaseDirectory` auf ein temporäres Extraktionsverzeichnis setzen kann. `%AppData%` und `Environment.CurrentDirectory` werden nicht verwendet.
- Verwendet wird `System.Text.Json` mit eingerückter Ausgabe (`WriteIndented = true`).
- Die Konfiguration enthält eine Versionsangabe, damit spätere Versionen der Konfigurationsstruktur erkannt und behandelt werden können.
- Wenn `ExCC.cfg` nicht existiert, wird sie mit sinnvollen Standardwerten gemäß der Spezifikation unten erstellt.
- Die Einstellungen werden beim Beenden der Anwendung gespeichert.

### 2.2 Schreibrechte und ungültige Konfiguration

- Beim Programmstart wird geprüft, ob im EXE-Verzeichnis geschrieben werden kann.
- Ist das nicht möglich, wird eine verständliche deutsche Meldung angezeigt. Fehler beim Erstellen oder Speichern der Konfiguration dürfen nicht zu einem stummen Absturz führen.
- Kann die Konfiguration beim Beenden nicht gespeichert werden, wird eine verständliche Fehlermeldung angezeigt. Nach Bestätigung wird die Anwendung trotzdem geschlossen.
- Ist die Konfigurationsdatei ungültig oder ihre Version nicht unterstützt, wird eine verständliche Fehlermeldung angezeigt. Anschließend verwendet ExCC Standardwerte und bleibt geöffnet, damit die Einstellungen angepasst werden können.

### 2.3 Einstellungen in der Benutzeroberfläche

Die Einstellungen werden auf der Hauptseite in zwei Spalten dargestellt. Die Überschrift lautet "Jahreskalender erstellen", darunter in kleinerer Schrift "Wähle die Einstellungen für deinen Excel-Kalender".

| Einstellung | Eingabe | Standardwert |
| --- | --- | --- |
| Kalenderjahr | Vierstellige Jahreszahl, zulässiger Bereich 1900–2100 | Aktuelles Jahr |
| Bundesland | Dropdown-Menü mit den 16 Bundesländern | Bayern |
| Textfarbe für Wochenenden und Feiertage | Auswahl: Grau, Rot, Blau, Grün, Gelb, Schwarz, Weiß | Schwarz |
| Hintergrundfarbe für Wochenenden und Feiertage | Auswahl: Grau, Rot, Blau, Grün, Gelb, Schwarz, Weiß | Grau |
| Spaltenbreite | Zahl für die Spaltenbreite in Excel; das Feld trägt die Beschriftung „Spaltenbreite“ ohne den Zusatz „(Excel)“ | 23 |
| Seitenränder oben, unten, links und rechts | Zahlenwerte in Zentimetern; die vier Felder stehen gemeinsam in einer umrahmten Gruppe mit der Überschrift „Seitenränder (cm)“ | Jeweils 0,5 cm |

Die linke Spalte enthält von oben nach unten Kalenderjahr, Bundesland, Textfarbe und Hintergrundfarbe. Die rechte Spalte enthält oben die Spaltenbreite und darunter die gemeinsame Gruppe „Seitenränder (cm)“. Die vier Seitenränder sind darin in zwei Reihen angeordnet: oben Oben und Unten, darunter Links und Rechts. Die einzelnen Feldbeschriftungen enthalten keinen Zusatz „(cm)“.

Die vollständige Tab-Reihenfolge lautet: Kalenderjahr, Bundesland, Textfarbe, Hintergrundfarbe, Spaltenbreite, Seitenrand Oben, Seitenrand Unten, Seitenrand Links, Seitenrand Rechts, Erstellen, Dokumentation, Info, Beenden.

Das Kalenderjahr wird bei jedem Start automatisch auf das aktuelle Jahr gesetzt.

Die Spaltenbreite 23 ist der Standardwert für neue Konfigurationen. Bereits gespeicherte Spaltenbreiten bleiben bei einem Update erhalten.

Die Dropdown-Auswahl für das Bundesland enthält:
Baden-Württemberg, Bayern, Berlin, Brandenburg, Bremen, Hamburg, Hessen, Mecklenburg-Vorpommern, Niedersachsen, Nordrhein-Westfalen, Rheinland-Pfalz, Saarland, Sachsen, Sachsen-Anhalt, Schleswig-Holstein und Thüringen.

Die Farbnamen verwenden die entsprechenden Farben der Excel-Standardpalette; es werden keine benutzerdefinierten Farbtöne vorausgesetzt.

### 2.4 Sprache und Protokollierung

- Die Spracheinstellung steht in `general.language`; der Standardwert ist `de-DE`.
- Logging wird über `logging.enabled` in `ExCC.cfg` gesteuert und ist standardmäßig deaktiviert. Es gibt keinen Logging-Schalter in der Benutzeroberfläche.
- Bei deaktiviertem Logging wird keine Logdatei angelegt.
- Bei aktiviertem Logging schreibt ExCC Start und Ende, wichtige Aktionen sowie Fehler in `ExCC.log` im Verzeichnis der EXE. Kalenderinhalte werden nicht protokolliert.
- Die Logdatei wird bei 1 MB rotiert; es werden bis zu drei Sicherungsdateien aufbewahrt.

### 2.5 Versionsnummer

- Die Programmversion wird im Format `x.y.zz` angezeigt. `x.y` wird manuell vorgegeben und startet mit `1.1`.
- `zz` ist ein automatisch hochgezählter Build-Zähler mit genau zwei Stellen und bei einstelligen Werten einer führenden Null; die erste Build-Nummer lautet `01`.
- Der Zähler wird bei jedem erfolgreichen Build des App-Projekts erhöht, unabhängig davon, ob Debug- oder Release-Konfiguration verwendet wird. Reine Testläufe, die das App-Projekt nicht neu bauen, erhöhen ihn nicht.
- Der aktuelle Zählerstand wird dauerhaft in `build-number.txt` im Projektstamm gespeichert und in die jeweilige App-Build-Version übernommen.
- Wird `x.y` manuell geändert, wird der Build-Zähler auf `01` zurückgesetzt.

## 3. Verhalten der Einstellungen im Kalender

- Der Kalender umfasst Januar bis Dezember des ausgewählten Jahres.
- Die Feiertage richten sich nach dem ausgewählten Bundesland.
- Es werden gesetzliche Feiertage berücksichtigt, die zumindest in einem Teil des ausgewählten Bundeslands gelten. Eine zusätzliche Gemeinde- oder Ortsauswahl gibt es nicht.
- Es gelten die heutigen Feiertagsregeln auch für Kalenderjahre, die vor oder nach der heutigen Rechtslage liegen.
- Regionale Feiertage werden mit ihrem Namen in Klammern dargestellt, zum Beispiel `(Mariä Himmelfahrt)`.
- Regionale Feiertage erhalten an Werktagen keine besondere Feiertags-Hintergrund- oder Textfarbe; sie werden wie normale Werktage dargestellt. Fällt ein regionaler Feiertag auf ein Wochenende, wird die Wochenendformatierung angewendet.
- Für sonstige Wochenenden und Feiertage werden die in der GUI ausgewählten Hintergrund- und Textfarben verwendet.
- Werktage, die keine Feiertage sind, haben einen weißen Hintergrund und schwarzen Text.
- Kalenderwochen werden nach ISO 8601 berechnet und in eckigen Klammern angezeigt. Die KW wird am Wochenbeginn ausgewiesen; für eine erste Kalenderwoche, die vor dem 1. Januar begonnen hat, steht sie beim ersten Kalendertag des Jahres.

## 4. Excel-Kalender

### 4.1 Aufbau

Der Kalender orientiert sich an der Beispieldatei [`calendar.xlsx`](./calendar.xlsx) und dem Screenshot [`calendar.png`](./calendar.png).

- Die Arbeitsmappe enthält ein Arbeitsblatt.
- Die zwölf Monate stehen als Spalten A bis L nebeneinander.
- Die Monatsüberschriften stehen in Zeile 3.
- Die Kalendertage stehen ab Zeile 4; nicht vorhandene Monatstage bleiben leer.
- Die Jahresüberschrift „Kalender für [Jahr]“ steht wie in der Vorlage in A1 und G1.
- Der Hinweis „Feiertage: Bundesland [Name]“ steht wie in der Vorlage in A35 und G35.
- Datums- und Wochentagsangaben sowie Schriftart und Formatierung orientieren sich an der Beispieldatei.
- Feiertagsnamen werden in den jeweiligen Tageszellen dargestellt.
- Kopf- und Fußzeilen der Excel-Seite bleiben leer.

### 4.2 Maße und Druckeinstellungen

- Die eingestellte Spaltenbreite und die vier Seitenränder werden an Excel übertragen.
- Die Seitenränder werden in Zentimetern angegeben.
- Für die Kalender-Tageszeilen 4–34 setzt ExCC keine Zeilenhöhe; Excel verwendet dafür seine Standardhöhe. Die Titelzeile 1 bleibt auf 25 und die Monatsüberschrift in Zeile 3 auf 23 gesetzt.
- Der Kalender wird beim Drucken auf der Seite horizontal und vertikal zentriert (Excel: „Seite einrichten > Seitenränder > Auf der Seite zentrieren“).
- ExCC setzt die Druckausrichtung des erzeugten Arbeitsblatts standardmäßig auf Querformat. Der Benutzer kann die Ausrichtung anschließend in Excel ändern.
- Weitere Druckeinstellungen wie Papierformat oder Skalierung nimmt ExCC nicht vor. Diese kann der Benutzer in Excel selbst festlegen; die Bildschirmansicht genügt.

### 4.3 Erstellen und Speichern

- Über die Schaltfläche **Erstellen** steuert ExCC Excel an und lässt dort den Kalender mit den aktuellen Einstellungen erstellen.
- Excel bleibt geöffnet. Der Benutzer wählt in Excel selbst Speicherort und Dateinamen und speichert die Arbeitsmappe über die üblichen Excel-Funktionen.
- ExCC bleibt nach erfolgreicher Erstellung ebenfalls geöffnet.

## 5. Hauptseite und Schaltflächen

Auf der Hauptseite gibt es folgende Schaltflächen:

- **Erstellen:** Erstellt den Kalender in Excel.
- **Dokumentation:** Zeigt den formatierten Inhalt von `docs/Nutzung.md` in einem scrollbaren Fenster an. Die Dokumentation wird in die Anwendung eingebettet, damit die portable EXE keine zusätzliche Dokumentationsdatei benötigt.
- **Info:** Zeigt die folgenden Angaben jeweils in einer eigenen Zeile und in dieser Reihenfolge: Programmname, Versionsnummer, Lizenz, Autor und Support-Adresse. Die Autorenzeile lautet `Autor: Bernd Schandl (KI-unterstützt)`. Die Support-Adresse lautet `ExCC-app@gmx.com`.
- **Beenden:** Beendet ExCC.

Die Schaltflächen stehen am unteren Rand in einer gemeinsamen Leiste über die gesamte verfügbare Inhaltsbreite. Ihre Reihenfolge von links nach rechts ist **Erstellen**, **Dokumentation**, **Info**, **Beenden**. Alle Schaltflächen sind gleich breit und die Abstände zwischen ihnen sind gleich groß.

Kann Excel nicht gestartet oder gesteuert werden oder schlägt die Kalendererstellung fehl, zeigt ExCC eine verständliche Fehlermeldung auf Deutsch. Nach Bestätigung der Meldung bleibt ExCC geöffnet.

## 6. Lizenz und Namensschutz

- Der Quellcode wird unter der MIT-Lizenz veröffentlicht.
- Für abgeleitete oder angepasste Werke soll eine Markenrichtlinie in `TRADEMARK.md` im Projektstamm festlegen, dass sie nicht unter den Namen **„ExCC“** oder **„Excel Calendar Creator“** veröffentlicht werden dürfen.

## 7. Motivation

Die `README.md` enthält einen Abschnitt „Motivation“ mit folgendem Text:

> Für die Erstellung der Applikation gibt es zwei Auslöser. Zum einen benutze ich seit vielen Jahren die Applikation Calendar2Excel von Nohman Shamshad. Leider wird sie nicht mehr gepflegt und funktioniert seit einiger Zeit auf meinem beruflichen PC nicht mehr. Zum anderen brauchte ich ein kleines Projekt, um KI-unterstützte Programmierung zu erproben. Tatsächlich habe ich keine Zeile Code selbst geschrieben.
