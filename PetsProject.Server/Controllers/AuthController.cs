using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.LoginQuery;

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
        if (response == "failed: User exist")
        {
            return BadRequest(response);
        }

        return Ok(new { Token = response });
    }
}
