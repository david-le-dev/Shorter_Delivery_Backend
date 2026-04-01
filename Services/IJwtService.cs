using ShorterDelivery.Api.Models;

namespace ShorterDelivery.Api.Services;

public interface IJwtService
{
    string CreateToken(User user);
    string CreatePasswordResetToken(string userId, int expiresMinutes = 10);
    bool TryValidatePasswordResetToken(string token, out string userId);
}
