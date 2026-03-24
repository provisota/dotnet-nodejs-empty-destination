using System.Text.Json.Serialization;

namespace DTOs
{
    public class UserDTO
    {
        [JsonPropertyName("id")]
        public int ID { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        public UserDTO(int id, string name, string email)
        {
            ID = id;
            Name = name;
            Email = email;
        }
    }
}
