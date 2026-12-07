# MessdatenImport

Kleine .NET-Konsolenanwendung (C#, .NET 8): liest Messdaten von Anlagen aus einer CSV-Datei, prüft sie,
speichert sie in einer SQL-Datenbank (SQLite) und wertet sie mit SQL aus.

Das Projekt ist ein Übungsprojekt, mit dem ich .NET, ADO.NET und SQL praktisch ausprobiere.
Die Daten in `data/messwerte.csv` sind erfundene Beispieldaten (Füllstand, Druck, Temperatur).

## Was das Programm macht

1. **Einlesen** (`CsvParser`): liest `Zeitstempel;Messstelle;Groesse;Wert;Einheit`. Ungültige Zeilen
   (falsche Spaltenzahl, fehlende Messstelle, Wert keine Zahl, Zeitstempel ungültig) werden nicht
   verworfen, sondern mit Zeilennummer gemeldet.
2. **Speichern** (`Datenbank.Speichern`): schreibt die gültigen Werte in einer Transaktion in die Tabelle
   `messwerte`. Ein `UNIQUE`-Schlüssel auf Zeitstempel, Messstelle und Größe verhindert Duplikate,
   ein zweiter Import derselben Datei legt nichts doppelt an.
3. **Auswerten** (`Datenbank.Auswerten`): Anzahl, Mittelwert, Minimum und Maximum je Messstelle und Größe
   per `GROUP BY`.

## Starten

Voraussetzung: [.NET 8 SDK](https://dotnet.microsoft.com/download)

```
cd MessdatenImport
dotnet run
```

Mit eigenen Dateien: `dotnet run -- pfad/zur/datei.csv pfad/zur/datenbank.db`

Der Import ist wiederholbar: Ein zweiter Lauf meldet, dass alle Werte schon vorhanden sind.

## Erwartete Ausgabe (Beispieldaten)

Die Beispieldatei enthält absichtlich vier fehlerhafte Zeilen und eine doppelte Zeile.
Das Programm meldet die Fehler und legt die doppelte Zeile nicht noch einmal an.

## Ideen zum Weiterbauen

- Unit-Tests für `CsvParser` mit xUnit
- Anbindung an SQL Server statt SQLite (`Microsoft.Data.SqlClient`)
- Grenzwerte pro Messstelle prüfen und Alarme ausgeben
- Konfiguration über `appsettings.json` statt Argumenten
