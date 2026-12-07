using Newtonsoft.Json;

namespace Aco228.Slack.Domain.Users;

public class SlackUserResponse : SlackOkResponse
{
    [JsonProperty("profile")]
    [System.Text.Json.Serialization.JsonPropertyName("profile")]
    public SlackUser Profile { get; set; }
}