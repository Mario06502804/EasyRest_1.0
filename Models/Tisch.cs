using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Threading;

namespace WPF_EasyRest.Models
{
    public class Tisch : INotifyPropertyChanged
    {
        private bool _besetzt;
        private DateTime? _startZeit;
        private string _anzeigeZeit = string.Empty;
        private DispatcherTimer? _timer;

        public int Nummer { get; set; }
        public string Name => $"Tisch {Nummer}";

        // abfrage ob der Tisch besetzt ist oder nicht 
        public bool Besetzt
        {
            get => _besetzt;
            set
            {
                if (_besetzt != value)
                {
                    _besetzt = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Farbe));
                }
            }
        }

        // Zeit die auf den tisch angezeigt wird 
        public string AnzeigeZeit
        {
            get => _anzeigeZeit;
            set { _anzeigeZeit = value; OnPropertyChanged(); }
        }

        // Farbe des Tisches in der UI, abhängig ob besetzt oder nicht
        public Brush Farbe => Besetzt ? Brushes.OrangeRed : Brushes.LightGreen;

        // startet den timer für tischzeit
        public void StartTimer()
        {
            _startZeit = DateTime.Now;
            Besetzt = true;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += (s, e) =>
            {
                if (_startZeit.HasValue)
                {
                    var dauer = DateTime.Now - _startZeit.Value;
                    AnzeigeZeit = $"{dauer.Hours:D2}:{dauer.Minutes:D2}:{dauer.Seconds:D2}";
                }
                else
                {
                    AnzeigeZeit = "00:00:00";
                }
            };
            _timer.Start();
        }

        // stoppt den timer und setzt zurück
        public void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Tick -= null;
                _timer = null;
            }

            _startZeit = null;
            AnzeigeZeit = string.Empty;
            Besetzt = false;
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
