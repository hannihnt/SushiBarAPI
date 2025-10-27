using System;


using System.Text.Json.Serialization;

namespace SushiBarAPI.Models
{
    public class Sushi
    {
        public int Id { get; set; }
        public string Name { get; set; }

        [JsonPropertyName("img_url")]
        public string? Img_Url { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
