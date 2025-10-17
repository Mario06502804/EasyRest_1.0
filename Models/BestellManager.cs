using System.Collections.ObjectModel;
using WPF_EasyRest.Services;

namespace WPF_EasyRest.Models
{
    public static class BestellManager
    {
        private static Dictionary<int, ObservableCollection<Artikel>> _bestellungen = new();

        static BestellManager()
        {
            // Beim Start versuchen zu laden
            _bestellungen = JsonService.LadeBestellungen();
        }

        public static ObservableCollection<Artikel> HoleBestellung(int tischnummer)
        {
            if (!_bestellungen.ContainsKey(tischnummer))
                _bestellungen[tischnummer] = new ObservableCollection<Artikel>();

            return _bestellungen[tischnummer];
        }

        public static void LeereBestellung(int tischnummer)
        {
            if (_bestellungen.ContainsKey(tischnummer))
                _bestellungen[tischnummer].Clear();

            JsonService.SpeichereBestellungen(_bestellungen);
        }

        public static void EntferneBestellung(int tischnummer)
        {
            if (_bestellungen.ContainsKey(tischnummer))
                _bestellungen.Remove(tischnummer);

            JsonService.SpeichereBestellungen(_bestellungen);
        }

        public static void Speichern()
        {
            JsonService.SpeichereBestellungen(_bestellungen);
        }
    }
}
