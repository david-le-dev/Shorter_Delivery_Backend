using Microsoft.AspNetCore.Identity;
using System.Net.Mail;
using ShorterDelivery.Api.Models;
using ShorterDelivery.Api.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace ShorterDelivery.Api.Services;

public class PasswordResetService : IPasswordResetService
{
    private readonly IUserRepository _users;
    private readonly IEmailService _email;
    private readonly IJwtService _jwt;
    private readonly ILogger<PasswordResetService> _logger;
    private readonly PasswordHasher<User> _hasher = new();

    private const int CodeLength = 6;
    private static readonly TimeSpan CodeTtl = TimeSpan.FromMinutes(10);
    private const int MaxAttempts = 5;
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(60);
    private const int ResetTokenExpiresMinutes = 3600;

    public PasswordResetService(
        IUserRepository users,
        IEmailService email,
        IJwtService jwt,
        ILogger<PasswordResetService> logger)
    {
        _users = users;
        _email = email;
        _jwt = jwt;
        _logger = logger;
    }

    public async Task RequestResetCodeAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return;

        var user = await _users.GetByEmailAsync(email.Trim().ToLower());
        if (user == null) return;

        if (user.ResetCodeLastSentAtUtc.HasValue &&
            DateTime.UtcNow - user.ResetCodeLastSentAtUtc.Value < ResendCooldown)
        {
            return;
        }

        var code = GenerateNumericCode(CodeLength);

        user.ResetCodeHash = HashCode(code);
        user.ResetCodeExpiresAtUtc = DateTime.UtcNow.Add(CodeTtl);
        user.ResetCodeAttempts = 0;
        user.ResetCodeLastSentAtUtc = DateTime.UtcNow;

        await _users.UpdateAsync(user);

        var subject = "Your password reset code";
        var body = $@"
            <div style='font-family:Arial'>
              <h2>Password Reset</h2>
              <p>Your reset code is:</p>
              <h1 style='letter-spacing:6px'>{code}</h1>
              <p>This code expires in {(int)CodeTtl.TotalMinutes} minutes.</p>
              <p>If you didn't request this, ignore this email.</p>
            </div>";

        try
        {
            await _email.SendAsync(user.Email, subject, body);
        }
        catch (SmtpException ex)
        {
            _logger.LogError(ex, "Password reset email failed for user {UserId}. SMTP rejected authentication.", user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Password reset email failed for user {UserId}.", user.Id);
        }
    }

    public async Task<string?> VerifyResetCodeAsync(string email, string code)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(code)) return null;

        var user = await _users.GetByEmailAsync(email.Trim().ToLower());
        if (user == null) return null;

        if (string.IsNullOrWhiteSpace(user.ResetCodeHash) || user.ResetCodeExpiresAtUtc == null)
            return null;

        if (DateTime.UtcNow > user.ResetCodeExpiresAtUtc.Value)
            return null;

        if (user.ResetCodeAttempts >= MaxAttempts)
            return null;

        var inputHash = HashCode(code.Trim());
        var isValidCode = SlowEquals(inputHash, user.ResetCodeHash);

        if (!isValidCode)
        {
            user.ResetCodeAttempts += 1;
            await _users.UpdateAsync(user);
            return null;
        }

        user.ResetCodeHash = null;
        user.ResetCodeExpiresAtUtc = null;
        user.ResetCodeAttempts = 0;
        user.ResetCodeLastSentAtUtc = null;
        await _users.UpdateAsync(user);

        return _jwt.CreatePasswordResetToken(user.Id, ResetTokenExpiresMinutes);
    }

    public async Task<(bool Success, string Error)> ResetPasswordAsync(string resetToken, string newPassword)
    {
        if (!_jwt.TryValidatePasswordResetToken(resetToken, out var userId))
        {
            return (false, "Invalid or expired reset token.");
        }

        var (isValid, passwordError) = PasswordPolicy.Validate(newPassword);
        if (!isValid)
        {
            return (false, passwordError);
        }

        var user = await _users.GetByIdAsync(userId);
        if (user == null)
        {
            return (false, "User not found.");
        }

        user.PasswordHash = _hasher.HashPassword(user, newPassword);
        await _users.UpdateAsync(user);
        return (true, string.Empty);
    }

    private static string GenerateNumericCode(int length)
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        var sb = new StringBuilder(length);
        for (int i = 0; i < length; i++)
            sb.Append((bytes[i] % 10).ToString());
        return sb.ToString();
    }

    private static string HashCode(string code)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(code));
        return Convert.ToHexString(bytes);
    }

    private static bool SlowEquals(string a, string b)
    {
        var ba = Encoding.UTF8.GetBytes(a);
        var bb = Encoding.UTF8.GetBytes(b);
        if (ba.Length != bb.Length) return false;

        int diff = 0;
        for (int i = 0; i < ba.Length; i++)
            diff |= ba[i] ^ bb[i];
        return diff == 0;
    }
}
