using WebApplication1.Models.Authentication;

namespace WebApplication1.Interface
{
    public interface IAuthService
    {
        Task<UserValidationResponse> LoginAsync(UserValidationRequest requestAuth);
    }
}
