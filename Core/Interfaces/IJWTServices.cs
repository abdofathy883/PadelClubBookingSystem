using Core.Models;

namespace Core.Interfaces
{
    public interface IJWTServices
    {
        Task<string> GenerateAccessTokenAsync(AppUser appUser);
        Task<RefreshToken> GenerateRefreshTokenAsync();
    }
}
