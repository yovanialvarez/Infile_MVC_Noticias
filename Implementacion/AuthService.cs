using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using WebApplication1.Interface;
using WebApplication1.Models.Authentication;

namespace WebApplication1.Implementacion
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration Configuration;
        private readonly string BaseUrl;

        public AuthService(HttpClient httpClient, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            Configuration = configuration;
            BaseUrl = Configuration["AuthAPI:BaseUrl"];
        }

        public async Task<UserValidationResponse> LoginAsync(UserValidationRequest requestAuth)
        {
            try
            {
                string url = $"{BaseUrl}";
                var response = await httpClient.PostAsJsonAsync(url, requestAuth);

                // Validar la respuesta
                if (!response.IsSuccessStatusCode)
                {
                    return new UserValidationResponse()
                    {
                        Success = false,
                        Message = "Login exitoso",
                    };
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                UserValidationResponse validationResponse = JsonSerializer.Deserialize<UserValidationResponse>(responseContent);

                if (validationResponse == null || !validationResponse.Success)
                {
                    return new UserValidationResponse()
                    {
                        Success = false,
                        Message = "Error usuario o contraseña incorrecta",
                    };
                }

                var token = GenerateJwtToken(requestAuth);
                var expiresAt = DateTime.UtcNow.AddHours(24);

                return new UserValidationResponse()
                {
                    Success = true,
                    Message = "Login exitoso",
                    Data = new LoginResponse
                    {
                        Token = token,
                        Name = requestAuth.Username,
                        ExpiresAt = expiresAt
                    }
                };
            }
            catch (Exception ex)
            {
                return new UserValidationResponse()
                {
                    Success = false,
                    Message = $"Error en el login: {ex.Message}",
                };
            }
        }

        private string GenerateJwtToken(UserValidationRequest user)
        {
            var jwtKey = this.Configuration["Jwt:Key"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
