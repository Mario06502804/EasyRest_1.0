using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using WPF_EasyRest.Models;

namespace WPF_EasyRest.Services
{
    public static class JsonService
    {
        private static readonly string ArtikelPfad =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "artikel.json");

        private static readonly string BestellungenPfad =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bestellungen.json");

        // ✅ Artikelliste laden
        public static List<Kategorie> LadeArtikel(string dateipfad)
        {
            if (!File.Exists(dateipfad))
                return new List<Kategorie>();

            string json = File.ReadAllText(dateipfad);
            var kategorien = JsonSerializer.Deserialize<List<Kategorie>>(json);
            return kategorien ?? new List<Kategorie>();
        }

        // ✅ Bestellungen speichern
        public static void SpeichereBestellungen(Dictionary<int, ObservableCollection<Artikel>> daten)
        {
            var json = JsonSerializer.Serialize(daten, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(BestellungenPfad, json);
        }

        // ✅ Bestellungen laden
        public static Dictionary<int, ObservableCollection<Artikel>> LadeBestellungen()
        {
            if (!File.Exists(BestellungenPfad))
                return new Dictionary<int, ObservableCollection<Artikel>>();

            string json = File.ReadAllText(BestellungenPfad);
            var daten = JsonSerializer.Deserialize<Dictionary<int, ObservableCollection<Artikel>>>(json);
            return daten ?? new Dictionary<int, ObservableCollection<Artikel>>();
        }
    }
}
