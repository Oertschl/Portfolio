using System.Globalization;

namespace MessdatenImport;

/// <summary>Ergebnis des Einlesens: gültige Messwerte und Fehlermeldungen für ungültige Zeilen.</summary>
public sealed record ParseErgebnis(List<Messwert> Gueltige, List<string> Fehler);

public static class CsvParser
{
    private const char Trenner = ';';

    /// <summary>
    /// Liest eine CSV-Datei mit der Kopfzeile "Zeitstempel;Messstelle;Groesse;Wert;Einheit".
    /// Ungültige Zeilen werden nicht abgebrochen, sondern als Fehler gesammelt.
    /// </summary>
    public static ParseErgebnis Lesen(string pfad)
    {
        var gueltige = new List<Messwert>();
        var fehler = new List<string>();
        string[] zeilen = File.ReadAllLines(pfad);

        // Zeile 0 ist die Kopfzeile, deshalb beginnt die Schleife bei 1.
        for (int i = 1; i < zeilen.Length; i++)
        {
            string zeile = zeilen[i];
            if (string.IsNullOrWhiteSpace(zeile))
            {
                continue;
            }

            string[] teile = zeile.Split(Trenner);
            if (teile.Length != 5)
            {
                fehler.Add($"Zeile {i + 1}: erwartet 5 Spalten, gefunden {teile.Length}");
                continue;
            }

            if (!DateTime.TryParse(
                    teile[0],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal,
                    out DateTime zeitstempel))
            {
                fehler.Add($"Zeile {i + 1}: ungültiger Zeitstempel '{teile[0]}'");
                continue;
            }

            string messstelle = teile[1].Trim();
            if (messstelle.Length == 0)
            {
                fehler.Add($"Zeile {i + 1}: Messstelle fehlt");
                continue;
            }

            if (!double.TryParse(
                    teile[3],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double wert))
            {
                fehler.Add($"Zeile {i + 1}: ungültiger Wert '{teile[3]}'");
                continue;
            }

            gueltige.Add(new Messwert(zeitstempel, messstelle, teile[2].Trim(), wert, teile[4].Trim()));
        }

        return new ParseErgebnis(gueltige, fehler);
    }
}
