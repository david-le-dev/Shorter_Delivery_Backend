using ShorterDelivery.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace ShorterDelivery.Api.DTOs.Auth;
public class RegisterRequestDto
{
    [Required]
    [MinLength(2)]
    public string Name{get;set;} = string.Empty;

    [Required]
    [EmailAddress]
    public string Email{get;set;} = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password{get;set;} = string.Empty;

    [Required]
    public string RetypePassword{get;set;} = string.Empty;

    public UserRole Role {get;set;}
}
