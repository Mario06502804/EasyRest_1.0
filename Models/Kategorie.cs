using System.Text.Json.Serialization;

namespace WPF_EasyRest.Models
{
    public class Kategorie
    {
        [JsonPropertyName("Name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("Unterkategorien")]
        public List<Unterkategorie> Unterkategorien { get; set; } = new();
    }

}
