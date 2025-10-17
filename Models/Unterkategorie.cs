using System.Text.Json.Serialization;

namespace WPF_EasyRest.Models
{
    public class Unterkategorie
    {
        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("ArtikelListe")]
        public List<Artikel> ArtikelListe { get; set; } = new();
    }
}
