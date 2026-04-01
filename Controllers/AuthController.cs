using Microsoft.AspNetCore.Mvc;
using ShorterDelivery.Api.DTOs.Auth;
using ShorterDelivery.Api.Services;



namespace  ShorterDelivery.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IPasswordResetService _reset;

    public AuthController(IAuthService auth, IPasswordResetService reset)
    {
        _auth = auth;
        _reset = reset;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto dto)
    {
        try
        {
            var res = await _auth.RegisterAsync(dto);
            return Ok(res);
        }
        catch(ArgumentException Ex)
        {
            return BadRequest(new{message = Ex.Message});
        }
    }
     [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        try
        {
            var res = await _auth.LoginAsync(dto);
            return Ok(res);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
[HttpPost("forgot-password")]
public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto dto)
{
    await _reset.RequestResetCodeAsync(dto.Email);
    return Ok(new { message = "If the email exists, a reset code has been sent." });
}

[HttpPost("verify-reset-code")]
public async Task<IActionResult> VerifyResetCode([FromBody] VerifyResetCodeRequestDto dto)
{
    var token = await _reset.VerifyResetCodeAsync(dto.Email, dto.Code);
    if (token == null) return BadRequest(new { message = "Invalid code or expired." });

    return Ok(new { resetToken = token });
}

[HttpPost("reset-password")]
public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto)
{
    var result = await _reset.ResetPasswordAsync(dto.ResetToken, dto.NewPassword);
    if (!result.Success) return BadRequest(new { message = result.Error });

    return Ok(new { message = "Password reset successfully." });
}
}
