using System.Text.Json.Serialization;

namespace RankedPlayTwitchChat.Tosu;

public class TosuFilterObject(string field, object[] keys)
{
    [JsonPropertyName("field")] public string Field { get; } = field;
    [JsonPropertyName("keys")] public object[] Keys { get; } = keys;
}