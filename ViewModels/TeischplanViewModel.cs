using System.Collections.ObjectModel;
using WPF_EasyRest.Models;

namespace WPF_EasyRest.ViewModels
{
    public class TischplanViewModel
    {
        public ObservableCollection<Tisch> Tische { get; set; } = new();

        public TischplanViewModel()
        {
            // Erstellt Tische automatisch
            for (int i = 10; i <= 50; i++)
                Tische.Add(new Tisch { Nummer = i });
        }
    }
}
