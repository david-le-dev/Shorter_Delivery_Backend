
using Microsoft.AspNetCore.Identity;
using ShorterDelivery.Api.DTOs.Auth;
using ShorterDelivery.Api.Models;
using ShorterDelivery.Api.Repositories;

namespace ShorterDelivery.Api.Services;

public class AuthService: IAuthService
{
    private readonly IUserRepository _user;
    private readonly IJwtService _jwt;

    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(IUserRepository users, IJwtService jwt)
    {
        _user = users;
        _jwt = jwt;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        dto.Email = dto.Email.Trim().ToLower();
        if(string.IsNullOrWhiteSpace(dto.Name))
           throw new ArgumentException("Name is required.");
        
        if(string.IsNullOrWhiteSpace(dto.Email))
          throw new ArgumentException("Email is required");

        if (string.IsNullOrWhiteSpace(dto.Password))
            throw new ArgumentException("Password is required.");

        if(dto.Password != dto.RetypePassword)
          throw new ArgumentException("Passwords do not match.");

        var (ok, error) = PasswordPolicy.Validate(dto.Password);
        if(!ok) throw new ArgumentException(error);  

        var existing = await _user.GetByEmailAsync(dto.Email);
        if (existing != null)
           throw new ArgumentException("Email is already registered.");

        var user = new User
        { Name = dto.Name.Trim(),
          Email = dto.Email.Trim(),
          Role = dto.Role
    
        }  ;

        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        await _user.CreateAsync(user);
        var token = _jwt.CreateToken(user);

        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString()

        };
}

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLower();
        var user = await _user.GetByEmailAsync(email);

        if(user == null)
          throw new ArgumentException("Invalid email or password");

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if(result == PasswordVerificationResult.Failed)
           throw new ArgumentException("Invalid email or password");

        var token = _jwt.CreateToken(user);     

        return new AuthResponseDto
        {
          Token = token,
          UserId = user.Id,
          Name = user.Name,
          Email = user.Email,
          Role = user.Role.ToString()  
        };
    }


}
