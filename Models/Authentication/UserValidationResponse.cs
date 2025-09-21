using System.Text.Json.Serialization;

namespace WebApplication1.Models.Authentication
{
    public class UserValidationResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public LoginResponse Data { get; set; }
    }
}
