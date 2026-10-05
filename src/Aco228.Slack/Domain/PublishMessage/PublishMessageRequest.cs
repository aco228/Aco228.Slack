using System.Text.Json.Serialization;
using Aco228.Slack.Domain.Blocks.Core;

namespace Aco228.Slack.Domain.PublishMessage;

public record PublishMessageRequest
{
    [JsonPropertyName("channel")]
    public string ChannelId { get; set; }
    
    [JsonPropertyName("thread_ts")]
    public string Thread { get; set; }
    
    [JsonPropertyName("text")]
    public string Message { get; set; }

    /// <summary>
    /// Standard Markdown (headings, lists, tables, task lists, highlighted code), at most 12,000 characters.
    /// Slack doesn't allow it together with <see cref="Message"/> or <see cref="Blocks"/>: set only one of them.
    /// </summary>
    [JsonPropertyName("markdown_text")]
    public string? MarkdownText { get; set; }
    
    [JsonPropertyName("link_names")]
    public string IncludeMentions { get; set; } = "1";
    
    [JsonPropertyName("unfurl_links")]
    public bool UnfurLinks { get; set; } = false;
    
    [JsonPropertyName("blocks")]
    public List<BlockBase> Blocks { get; set; }

    [System.Text.Json.Serialization.JsonIgnore] public bool ForceSend { get; set; } = false;
}