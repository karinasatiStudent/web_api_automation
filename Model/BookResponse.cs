using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace web_api_automation.Model
{
    public class BookResponse
    {
        [JsonPropertyName("id")]
        public string? BookId { get; set; }

        [JsonPropertyName("title")]
        public string? BookTitle { get; set; }

        [JsonPropertyName("author")]
        public string? BookAuthor { get; set; }

        [JsonPropertyName("isbn")]
        public string? ISBN { get; set; }

        [JsonPropertyName("publishedDate")]
        public string? BookPublishedDate { get; set; }
    }
}
