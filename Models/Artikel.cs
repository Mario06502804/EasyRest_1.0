using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WPF_EasyRest.Models
{
    public class Artikel : INotifyPropertyChanged
    {
        [JsonPropertyName("PLU")]
        public int PLU { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Preis")]
        public decimal Preis { get; set; }

        private int _mengeGesamt;
        private int _fixierteMenge;

        public int MengeGesamt
        {
            get => _mengeGesamt;
            set
            {
                _mengeGesamt = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Gesamt));
                OnPropertyChanged(nameof(MengeÄnderbar));
            }
        }

        public int FixierteMenge
        {
            get => _fixierteMenge;
            set
            {
                _fixierteMenge = value;
                OnPropertyChanged(nameof(MengeÄnderbar));
            }
        }

        // Berechnete Eigenschaften
        public int MengeÄnderbar => MengeGesamt - FixierteMenge;
        public decimal Gesamt => Preis * MengeGesamt;

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
