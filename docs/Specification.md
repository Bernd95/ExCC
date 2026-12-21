# Allgemeine Anforderungen
- Eine kleine, portable Windows-Anwendung
- Läuft unter Windows 11
- Einstellungen werden in einer Textdatei (JSON) im selben Verzeichnis gespeichert. Im JSON soll auch eine Version abgelegt sein, damit ich später damit umgehen kann, dass es unterschiedliche Versionen der Einstellungs-Datei gibt.
- Keine zusätzliche Installation erforderlich (wie z. B. eine Python-Laufzeitumgebung)
- Der Name der Anwendung ist ExCC, was für „Excel Calendar Creator“ steht
- Die Anwendung lehnt sich an Ideen von Calendar2Excel.exe von Nohman Shamshad auf www.shamshed.de an
- Die Standardsprache ist Deutsch, der Code sollte jedoch für Mehrsprachigkeit ausgelegt sein
# Funktionsumfang
- Die Anwendung soll Excel aufrufen, und Excel soll dann einen Kalender wie in der Beispiel-Datei calender.xlsx erstellen
- Nach dem Öffnen der Anwendung stehen verschiedene Einstellungen zur Verfügung, wie die folgenden (die Standardwerte stehen in Klammern):
    - Kalenderjahr als vierstellige Zahl (aktuelles Jahr)
	- Bundesland als Dropdown-Menü mit den Werten Baden-Württemberg, Bayern, Berlin, Brandenburg, Bremen, Hamburg, Hessen, Mecklenburg-Vorpommern, Niedersachsen, Nordrhein-Westfalen, Rheinland-Pfalz, Saarland, Sachsen, Sachsen-Anhalt, Schleswig-Holstein, Thüringen (Bayern)
	- Spaltenbreite als Zahl (21)
	- Hintergrundfarbe für Wochenenden/Feiertage mit den Werten Grau, Rot, Blau, Grün, Gelb, Schwarz, Weiß (Grau)
	- Textfarbe für Wochenenden/Feiertage mit den Werten Grau, Rot, Blau, Grün, Gelb, Schwarz, Weiß (Schwarz)
	- Seitenränder oben, unten, links, rechts (jeweils 0,5)
- Die Einstellungen haben folgende Auswirkungen:
    - Kalenderjahr -> Der Kalender wird für Januar bis Dezember des jeweiligen Jahrs erstellt
	- Bundesland -> Es werden die Feiertage des jeweilgen Bundeslands in den Kalender eingetragen
	- Spaltenbreite -> Die Breite der Spalten in Excel
	- Hintergrundfarbe -> Farbe der Zellen für Wochenenden und Feiertage
	- Textfarbe -> Textfarbe für Wochenenden und Feiertage
	- Seitenränder -> Einstellung der Ränder in Excel
- FÜr Werktage (also nicht Wochenenden und Feiertage) ist die Hintergrundfarbe weiß und die Textfarbe schwarz.
- Die Einstellungen können auf einer Seite oder über mehrere sinnvolle Tabs verteilt sein.
- Beim Beenden der Applikation werden die aktuellen Einstellungen in einer Textdatei (JSON?) im Verzeichnis der Application gespeichert.
- Wenn im aktuellen Verzeichnis nicht gespeichert werden kann, soll eine Fehlermeldung angezeigt werden, die darauf hinweist, dass die Einstellungen nicht gespeichert werden können. Bei Bestätigung der Fehlermeldung wird das Programm trotzdem geschlossen.
- Auf der Hauptseite gibt es folgende Knöpfe:
    - OK -> Excel wird angesteuert und ein Kalender mit den aktuellen Einstellungen erzeugt; das Programm wird beendet
	- Beenden -> Das Programm wird beendet
	- Info -> Es wird der Name des Programms, die Lizenz und die Support-Adresse angezeigt. Als Support-Adresse wird zunächst ein Platzhalter für eine Email-Adresse verwendet.
# Ergebnis in Excel
- Siehe das Beispiel in calender.xlsx
- KOpf und Fußzeilen sollen leer sein
- Schriftart und Ausprägung werden wir im Beispiel verwendet
- Maße und Farben richten sich nach den Einstellungen aus dem Programm
- Die Kalenderwochen nach deutscher Zählweise werden in eckigen Klammern angezeigt

# Lizenz
- Das Programm soll unter einer Open Source Lizenz stehen, die es jedem erlaubt, den Code für eigene Zwecke zu verwenden.