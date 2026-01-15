using System.Text.Json.Serialization;

namespace ExerciceAPI_PocketMonster.Classes;
internal class APIPocketMonsterResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

}
