using Newtonsoft.Json;

namespace Aco228.Slack.Domain;

public class SlackOkResponse
{
    [JsonProperty("ok")]
    [System.Text.Json.Serialization.JsonPropertyName("ok")]
    public bool Ok { get; set; }

    [JsonProperty("error")]
    [System.Text.Json.Serialization.JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonProperty("needed")]
    [System.Text.Json.Serialization.JsonPropertyName("needed")]
    public string? Needed { get; set; }
}
