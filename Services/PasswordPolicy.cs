using System.Text.RegularExpressions;
namespace ShorterDelivery.Api.Services;


public static class PasswordPolicy
{
    private static readonly Regex Rx = new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\W).{8,}$");
    public static (bool ok, string error) Validate (string password)
    {
        if (string.IsNullOrWhiteSpace(password))
           return (false, "Password cannot be empty");
        if(!Rx.IsMatch(password))
            return (false,"Password must be at least 8 characters long, contain at least one uppercase letter, one lowercase letter, and one special character.");
        return (true, "");    
    
    }
}