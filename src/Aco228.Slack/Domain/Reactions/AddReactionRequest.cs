using System.Text.Json.Serialization;

namespace Aco228.Slack.Domain.Reactions;

public class AddReactionRequest
{
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    /// <summary>Ts of the message to react to.</summary>
    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; }

    /// <summary>Emoji name without colons, e.g. "eyes".</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }
}
