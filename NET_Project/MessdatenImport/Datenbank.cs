using System.Globalization;
using Microsoft.Data.Sqlite;

namespace MessdatenImport;

/// <summary>Speichert Messwerte in einer SQLite-Datenbank und wertet sie mit SQL aus.</summary>
public sealed class Datenbank : IDisposable
{
    private readonly SqliteConnection _verbindung;

    public Datenbank(string pfad)
    {
        _verbindung = new SqliteConnection($"Data Source={pfad}");
        _verbindung.Open();
        TabelleAnlegen();
    }

    private void TabelleAnlegen()
    {
        using SqliteCommand befehl = _verbindung.CreateCommand();
        // UNIQUE verhindert, dass derselbe Messwert bei einem zweiten Import doppelt gespeichert wird.
        befehl.CommandText = @"
            CREATE TABLE IF NOT EXISTS messwerte (
                id          INTEGER PRIMARY KEY AUTOINCREMENT,
                zeitstempel TEXT NOT NULL,
                messstelle  TEXT NOT NULL,
                groesse     TEXT NOT NULL,
                wert        REAL NOT NULL,
                einheit     TEXT NOT NULL,
                UNIQUE (zeitstempel, messstelle, groesse)
            );";
        befehl.ExecuteNonQuery();
    }

    /// <summary>Speichert alle Messwerte in einer Transaktion und gibt die Zahl der neu angelegten Zeilen zurück.</summary>
    public int Speichern(IEnumerable<Messwert> werte)
    {
        int neu = 0;

        using SqliteTransaction transaktion = _verbindung.BeginTransaction();
        using SqliteCommand befehl = _verbindung.CreateCommand();
        befehl.Transaction = transaktion;
        befehl.CommandText = @"
            INSERT OR IGNORE INTO messwerte (zeitstempel, messstelle, groesse, wert, einheit)
            VALUES ($zeit, $stelle, $groesse, $wert, $einheit);";

        // Parameter statt String-Verkettung: schützt vor SQL-Injection.
        SqliteParameter pZeit = befehl.Parameters.Add("$zeit", SqliteType.Text);
        SqliteParameter pStelle = befehl.Parameters.Add("$stelle", SqliteType.Text);
        SqliteParameter pGroesse = befehl.Parameters.Add("$groesse", SqliteType.Text);
        SqliteParameter pWert = befehl.Parameters.Add("$wert", SqliteType.Real);
        SqliteParameter pEinheit = befehl.Parameters.Add("$einheit", SqliteType.Text);

        foreach (Messwert w in werte)
        {
            pZeit.Value = w.Zeitstempel.ToString("o", CultureInfo.InvariantCulture);
            pStelle.Value = w.Messstelle;
            pGroesse.Value = w.Groesse;
            pWert.Value = w.Wert;
            pEinheit.Value = w.Einheit;

            // ExecuteNonQuery liefert 1, wenn eingefügt wurde, und 0, wenn die Zeile schon existierte.
            neu += befehl.ExecuteNonQuery();
        }

        transaktion.Commit();
        return neu;
    }

    /// <summary>Anzahl, Mittelwert, Minimum und Maximum je Messstelle und Größe.</summary>
    public List<Auswertung> Auswerten()
    {
        var ergebnis = new List<Auswertung>();

        using SqliteCommand befehl = _verbindung.CreateCommand();
        befehl.CommandText = @"
            SELECT messstelle, groesse, einheit, COUNT(*), AVG(wert), MIN(wert), MAX(wert)
            FROM messwerte
            GROUP BY messstelle, groesse, einheit
            ORDER BY messstelle, groesse;";

        using SqliteDataReader leser = befehl.ExecuteReader();
        while (leser.Read())
        {
            ergebnis.Add(new Auswertung(
                leser.GetString(0),
                leser.GetString(1),
                leser.GetString(2),
                leser.GetInt32(3),
                leser.GetDouble(4),
                leser.GetDouble(5),
                leser.GetDouble(6)));
        }

        return ergebnis;
    }

    public void Dispose() => _verbindung.Dispose();
}

public sealed record Auswertung(
    string Messstelle,
    string Groesse,
    string Einheit,
    int Anzahl,
    double Mittelwert,
    double Minimum,
    double Maximum);
