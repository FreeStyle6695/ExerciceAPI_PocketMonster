using System.Text.Json.Serialization;

namespace ExerciceAPI_PocketMonster.Classes;

public class Abilities
{
    [JsonPropertyName("abilities")]
    public List<string> AbilityName { get; set; } = new List<string>();
}
