using System.Text.Json.Serialization;

namespace Application.DTOs
{
    public class LoginDTO
    {
        public string AccessToken { get; set; } = null!;

        [JsonIgnore]
        public string RefreshToken { get; set; } = null!;

        public LoginDTO() { }

        public LoginDTO(string accessToken, string refreshToken)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }
}
