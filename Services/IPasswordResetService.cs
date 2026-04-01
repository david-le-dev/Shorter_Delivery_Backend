namespace ShorterDelivery.Api.Services;

public interface IPasswordResetService
{
    Task RequestResetCodeAsync(string email);
    Task<string?> VerifyResetCodeAsync(string email, string code);
    Task<(bool Success, string Error)> ResetPasswordAsync(string resetToken, string newPassword);
}
