using MessdatenImport;

// Aufruf: dotnet run [csv-datei] [datenbank-datei]
string csvPfad = args.Length > 0 ? args[0] : Path.Combine("data", "messwerte.csv");
string dbPfad = args.Length > 1 ? args[1] : "messdaten.db";

if (!File.Exists(csvPfad))
{
    Console.Error.WriteLine($"CSV-Datei nicht gefunden: {csvPfad}");
    return 1;
}

ParseErgebnis eingelesen = CsvParser.Lesen(csvPfad);
Console.WriteLine($"Gelesen: {eingelesen.Gueltige.Count} gültige Zeilen, {eingelesen.Fehler.Count} fehlerhafte Zeilen.");
foreach (string fehler in eingelesen.Fehler)
{
    Console.WriteLine($"  - {fehler}");
}

using var datenbank = new Datenbank(dbPfad);
int neu = datenbank.Speichern(eingelesen.Gueltige);
Console.WriteLine($"Gespeichert: {neu} neue Messwerte ({eingelesen.Gueltige.Count - neu} bereits vorhanden).");

Console.WriteLine();
Console.WriteLine("Auswertung je Messstelle:");
foreach (Auswertung a in datenbank.Auswerten())
{
    Console.WriteLine(
        $"{a.Messstelle,-10} {a.Groesse,-11} n={a.Anzahl,2}  Mittel={a.Mittelwert,8:F2}  Min={a.Minimum,8:F2}  Max={a.Maximum,8:F2} {a.Einheit}");
}

return 0;
