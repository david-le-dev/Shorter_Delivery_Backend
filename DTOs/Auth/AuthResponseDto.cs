using Microsoft.AspNetCore.SignalR;
using ShorterDelivery.Api.Models;
namespace ShorterDelivery.Api.DTOs.Auth;

public class AuthResponseDto
{
    public string Token {get;set;} = string.Empty;
    public string UserId {get;set;} = string.Empty;
    public string Name{get; set;} = string.Empty;
    public string Email{get; set;} = string.Empty;
    public string Role {get; set;} = string.Empty;

}