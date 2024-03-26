using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.LoginQuery;
using PetsProject.Server.Query.Token;
using System.IdentityModel.Tokens.Jwt;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ILogin _loginService;

    public AuthController(ILogin loginService)
    {
        _loginService = loginService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login([FromBody] LoginModel login)
    {
        var response = await _loginService.LoginAsync(login);
        if (response == "Unauthorized")
        {
            return BadRequest(response);
        }

        return Ok(new { Token = response });
    }

    [HttpPost("logout")]
    public async Task<ActionResult> Logout()
    {
        var tokenId = User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
        if (tokenId == null)
        {
            return BadRequest("fail: token is empty");
        }
        var response = await _loginService.LogoutAsync(tokenId);
        if (response == "successful")
        {
            return Ok();
        }
        else
        {
            return BadRequest(response);
        }

    }

}
