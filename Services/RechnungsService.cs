namespace WPF_EasyRest.Services
{
    public class RechnungsService
    {
        // Für später wenn ein Drucker angeschlossen ist!!!


        //public string Speichern(int tischNr, IEnumerable<Artikel> artikelListe, decimal netto, decimal mwst, decimal gesamt, bool istZwischen)
        //{
        //    string ordner = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Rechnungen");
        //    Directory.CreateDirectory(ordner);

        //    string typ = istZwischen ? "Zwischenrechnung" : "Endrechnung";
        //    string dateiname = $"Tisch_{tischNr}_{typ}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
        //    string pfad = Path.Combine(ordner, dateiname);

        //    using StreamWriter sw = new(pfad);
        //    sw.WriteLine("╔════════════════════════════════╗");
        //    sw.WriteLine($"║ EasyRest {typ}                ║");
        //    sw.WriteLine("╚════════════════════════════════╝");
        //    sw.WriteLine($"Tisch: {tischNr}                 ");
        //    sw.WriteLine($"Datum: {DateTime.Now:G}          ");
        //    sw.WriteLine("----------------------------------");
        //    sw.WriteLine("Artikel                     Preis ");
        //    sw.WriteLine("----------------------------------");

        //    foreach (var artikel in artikelListe)
        //        sw.WriteLine($"{artikel.MengeGesamt}x {artikel.Name,-25} {artikel.Gesamt,10:C}");

        //    sw.WriteLine("----------------------------------");
        //    sw.WriteLine($"Netto:   {netto,10:C}            ");
        //    sw.WriteLine($"MwSt:    {mwst,10:C}             ");
        //    sw.WriteLine($"Gesamt:  {gesamt,10:C}           ");
        //    sw.WriteLine("----------------------------------");
        //    sw.WriteLine("Vielen Dank für Ihren Besuch!");

        //    return pfad;
    }
}

