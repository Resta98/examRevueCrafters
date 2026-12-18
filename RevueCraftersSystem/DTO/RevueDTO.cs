using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RevueCraftersSystem.DTO
{
    internal class RevueDTO
    {
        [JsonPropertyName("revueId")]
        public string? RevueId { get; set; }

        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
}
