using System.Text.Json.Serialization;

namespace Models
{
    public class OrderResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("item")]
        public string Item { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
    }
}
