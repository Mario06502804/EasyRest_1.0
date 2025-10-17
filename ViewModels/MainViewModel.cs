using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WPF_EasyRest.Helpers;
using WPF_EasyRest.Models;
using WPF_EasyRest.Services;
using WPF_EasyRest.View;

namespace WPF_EasyRest.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private List<Kategorie> AlleKategorien { get; set; } = new();

        // Binding-Listen
        public ObservableCollection<string> Kategorien { get; set; } = new();
        public ObservableCollection<string> Unterkategorien { get; set; } = new();
        public ObservableCollection<Artikel> ArtikelListe { get; set; } = new();

        private ObservableCollection<Artikel> _bestellungAktuell = new();
        public ObservableCollection<Artikel> BestellungAktuell
        {
            get => _bestellungAktuell;
            private set { _bestellungAktuell = value; OnPropertyChanged(); AktualisiereGesamtpreis(); }
        }

        private decimal _gesamtpreis;
        public decimal Gesamtpreis
        {
            get => _gesamtpreis;
            set { _gesamtpreis = value; OnPropertyChanged(); }
        }

        private decimal _mwstSatz = 0.19m;
        public decimal MwstSatz
        {
            get => _mwstSatz;
            set
            {
                _mwstSatz = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(MwstBetrag));
                OnPropertyChanged(nameof(NettoPreis));
            }
        }

        private int _aktuellerTisch = 1;
        public int AktuellerTisch
        {
            get => _aktuellerTisch;
            private set { _aktuellerTisch = value; OnPropertyChanged(); }
        }

        public decimal NettoPreis => Math.Round(Gesamtpreis / (1 + MwstSatz), 2);
        public decimal MwstBetrag => Math.Round(Gesamtpreis - NettoPreis, 2);

        // Commands
        public ICommand KategorieKlickCommand { get; }
        public ICommand UnterkategorieKlickCommand { get; }
        public ICommand ArtikelKlickCommand { get; }
        public ICommand ArtikelErhöhenCommand { get; }
        public ICommand EntferneArtikelCommand { get; }
        public ICommand RechnungSpeichernCommand { get; }
        public ICommand ZwischenRechnungCommand { get; }
        public ICommand NeueBestellungCommand { get; }
        public ICommand ZurückZumTischplanCommand { get; }
        public ICommand TischSchließenCommand { get; }

        // Konstruktor
        public MainViewModel(int startTisch = 1)
        {
            KategorieKlickCommand = new RelayCommand<string>(KategorieKlick);
            UnterkategorieKlickCommand = new RelayCommand<string>(UnterkategorieKlick);
            ArtikelKlickCommand = new RelayCommand<Artikel>(ArtikelKlick);
            ArtikelErhöhenCommand = new RelayCommand<Artikel>(ArtikelErhöhen);
            EntferneArtikelCommand = new RelayCommand<Artikel>(ArtikelEntfernen);
            RechnungSpeichernCommand = new RelayCommand<object>(_ => BestellungSenden(false));
            ZwischenRechnungCommand = new RelayCommand<object>(_ => BestellungSenden(true));
            NeueBestellungCommand = new RelayCommand<object>(_ => NeueBestellung());
            ZurückZumTischplanCommand = new RelayCommand<object>(_ => ÖffneTischplan());
            TischSchließenCommand = new RelayCommand<object>(_ => TischAbrechnung());

            string pfad = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "artikel.json");
            LadeArtikelAusDatei(pfad);
            SetAktuellerTisch(startTisch);
        }

        public MainViewModel() : this(1) { }

        // Tisch laden
        public void SetAktuellerTisch(int tischnummer)
        {
            if (tischnummer <= 0) tischnummer = 1;
            AktuellerTisch = tischnummer;
            BestellungAktuell = BestellManager.HoleBestellung(tischnummer);

            foreach (var artikel in BestellungAktuell)
                artikel.FixierteMenge = artikel.MengeGesamt;

            AktualisiereGesamtpreis();
        }

        // Artikel laden
        private void LadeArtikelAusDatei(string dateipfad)
        {
            try
            {
                if (!File.Exists(dateipfad))
                {
                    MessageBox.Show($"Datei '{dateipfad}' wurde nicht gefunden!");
                    return;
                }

                var kategorien = JsonService.LadeArtikel(dateipfad);
                AlleKategorien = kategorien;
                Kategorien.Clear();
                Unterkategorien.Clear();
                ArtikelListe.Clear();

                foreach (var kat in kategorien)
                    Kategorien.Add(kat.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Artikel: {ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void KategorieKlick(string? kategorie)
        {
            if (string.IsNullOrEmpty(kategorie)) return;

            Unterkategorien.Clear();
            ArtikelListe.Clear();

            var gewählteKategorie = AlleKategorien.FirstOrDefault(k =>
                string.Equals(k.Name.Trim(), kategorie.Trim(), StringComparison.OrdinalIgnoreCase));

            if (gewählteKategorie != null)
                foreach (var unter in gewählteKategorie.Unterkategorien)
                    Unterkategorien.Add(unter.Name);
        }

        private void UnterkategorieKlick(string? unter)
        {
            if (string.IsNullOrEmpty(unter)) return;
            ArtikelListe.Clear();

            var unterkat = AlleKategorien.SelectMany(k => k.Unterkategorien)
                                         .FirstOrDefault(u => u.Name == unter);

            if (unterkat != null)
                foreach (var artikel in unterkat.ArtikelListe)
                    ArtikelListe.Add(artikel);
        }

        private void ArtikelKlick(Artikel? artikel)
        {
            if (artikel == null) return;

            var bestehend = BestellungAktuell.FirstOrDefault(a => a.PLU == artikel.PLU);
            if (bestehend != null)
                bestehend.MengeGesamt++;
            else
                BestellungAktuell.Add(new Artikel
                {
                    PLU = artikel.PLU,
                    Name = artikel.Name,
                    Preis = artikel.Preis,
                    FixierteMenge = 0,
                    MengeGesamt = 1
                });

            AktualisiereGesamtpreis();
            Persistiere();
        }

        private void ArtikelErhöhen(Artikel? artikel)
        {
            if (artikel == null) return;
            artikel.MengeGesamt++;
            AktualisiereGesamtpreis();
            Persistiere();
        }

        private void ArtikelEntfernen(Artikel? artikel)
        {
            if (artikel == null) return;

            if (artikel.MengeÄnderbar > 0)
            {
                artikel.MengeGesamt--;
                if (artikel.MengeGesamt == 0)
                    BestellungAktuell.Remove(artikel);

                AktualisiereGesamtpreis();
                Persistiere();
            }
            else
            {
                MessageBox.Show("Gebuchte Artikel können nicht gelöscht werden.",
                                "Nicht erlaubt", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Persistiere()
        {
            BestellManager.Speichern();
        }

        private void AktualisiereGesamtpreis()
        {
            Gesamtpreis = BestellungAktuell.Sum(a => a.Gesamt);
            OnPropertyChanged(nameof(NettoPreis));
            OnPropertyChanged(nameof(MwstBetrag));
        }

        private void NeueBestellung()
        {
            if (BestellungAktuell.Count == 0) return;

            var result = MessageBox.Show($"Bestellung für Tisch {AktuellerTisch} wirklich löschen?",
                                         "Neue Bestellung", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                BestellManager.LeereBestellung(AktuellerTisch);
                BestellungAktuell = BestellManager.HoleBestellung(AktuellerTisch);
                AktualisiereGesamtpreis();
            }
        }

        private void BestellungSenden(bool istZwischen)
        {
            if (BestellungAktuell.Count == 0)
            {
                MessageBox.Show("Keine Artikel in Bestellung.", "Hinweis",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string ordner = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bestellungen");
            Directory.CreateDirectory(ordner);
            string typ = istZwischen ? "Zwischenrechnung" : "Bestellung";
            string dateiname = $"Tisch_{AktuellerTisch}_{typ}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
            string pfad = Path.Combine(ordner, dateiname);

            using (StreamWriter sw = new StreamWriter(pfad))
            {
                sw.WriteLine($"╔════════════════════════════════╗");
                sw.WriteLine($"║           EasyRest              ║");
                sw.WriteLine($"╚════════════════════════════════╝");
                sw.WriteLine($"Tisch:{AktuellerTisch}   Datum: {DateTime.Now:G}");
                sw.WriteLine("----------------------------------------------");
                sw.WriteLine("Artikel                     Menge    Preis");
                sw.WriteLine("----------------------------------------------");

                foreach (var artikel in BestellungAktuell)
                {
                    string name = artikel.Name.PadRight(25);
                    string menge = artikel.MengeGesamt.ToString().PadLeft(5);
                    string preis = artikel.Gesamt.ToString("C").PadLeft(10);
                    sw.WriteLine($"{name}{menge}{preis}");
                }

                sw.WriteLine("----------------------------------------------");
                sw.WriteLine($"Gesamt:                   {Gesamtpreis,10:C}");
                sw.WriteLine("----------------------------------------------");
            }

            MessageBox.Show($"Tisch {AktuellerTisch} wurde gespeichert.",
                            $"{typ}", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ÖffneTischplan()
        {
            try
            {
                var tischplan = new TischplanWindow();
                tischplan.Show();

                foreach (Window win in Application.Current.Windows)
                    if (win is MainWindow)
                    {
                        win.Close();
                        break;
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Öffnen des Tischplans:\n" + ex.Message);
            }
        }

        private void TischAbrechnung()
        {
            if (BestellungAktuell.Count == 0)
            {
                MessageBox.Show($"Tisch {AktuellerTisch} war bereits leer.",
                                "Tisch schließen", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Möchten Sie Tisch: {AktuellerTisch} wirklich abrechnen?\nDie Rechnung wird automatisch gespeichert.",
                "Tisch schließen", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                string ordner = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Rechnungen");
                Directory.CreateDirectory(ordner);

                string dateiname = $"Tisch_{AktuellerTisch}_Rechnung_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
                string pfad = Path.Combine(ordner, dateiname);

                using (StreamWriter sw = new StreamWriter(pfad))
                {
                    sw.WriteLine($"╔════════════════════════════════════╗");
                    sw.WriteLine($"║       EasyRest - Rechnung           ║");
                    sw.WriteLine($"╚════════════════════════════════════╝");
                    sw.WriteLine($"Tisch: {AktuellerTisch}");
                    sw.WriteLine($"Datum: {DateTime.Now:G}");
                    sw.WriteLine("----------------------------------------------------");
                    sw.WriteLine("Artikel                   Menge     Preis");
                    sw.WriteLine("----------------------------------------------------");

                    foreach (var artikel in BestellungAktuell)
                    {
                        string name = artikel.Name.PadRight(25);
                        string menge = artikel.MengeGesamt.ToString().PadLeft(8);
                        string preis = artikel.Gesamt.ToString("C").PadLeft(10);
                        sw.WriteLine($"{name}{menge}{preis}");
                    }

                    sw.WriteLine("----------------------------------------------------");
                    sw.WriteLine($"Netto:    {NettoPreis,10:C}");
                    sw.WriteLine($"MwSt:     {MwstBetrag,10:C}");
                    sw.WriteLine($"Gesamt:   {Gesamtpreis,10:C}");
                    sw.WriteLine("----------------------------------------------------");
                    sw.WriteLine("Vielen Dank für Ihren Besuch!");
                }

                // Bestellung aus Speicher entfernen
                BestellManager.LeereBestellung(AktuellerTisch);
                BestellungAktuell = BestellManager.HoleBestellung(AktuellerTisch);
                AktualisiereGesamtpreis();

                MessageBox.Show($"Tisch {AktuellerTisch} wurde gespeichert und geschlossen.",
                                "Tisch geschlossen", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Schließen: {ex.Message}", "Fehler",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
