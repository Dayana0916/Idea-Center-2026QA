using System.Text.Json.Serialization;

namespace ExamPepIdeaCenter.Models
{
    internal class IdeaDTO
    {
        [JsonPropertyName("title")]

        public string? Title { get; set; }

        [JsonPropertyName("description")]

        public string? Description { get; set; }

        [JsonPropertyName("url")]

        public string? Url { get; set; }
    }
}
