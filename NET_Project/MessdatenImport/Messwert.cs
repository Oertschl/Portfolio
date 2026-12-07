namespace MessdatenImport;

/// <summary>Ein einzelner Messwert einer Messstelle (z. B. Füllstand, Druck, Temperatur).</summary>
public sealed record Messwert(
    DateTime Zeitstempel,
    string Messstelle,
    string Groesse,
    double Wert,
    string Einheit);
