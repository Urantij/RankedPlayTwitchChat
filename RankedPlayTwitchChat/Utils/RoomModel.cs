using System.Text.Json.Serialization;

namespace RankedPlayTwitchChat.Utils;

public class RoomModel
{
    [JsonPropertyName("id")] public int Id { get; set; }

    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;

    [JsonPropertyName("starts_at")] public DateTimeOffset StartsAt { get; set; }
}