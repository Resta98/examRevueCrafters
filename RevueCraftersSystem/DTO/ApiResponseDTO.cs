using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RevueCraftersSystem.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("revueId")]
        public string? RevueId { get; set; }
    }
}
