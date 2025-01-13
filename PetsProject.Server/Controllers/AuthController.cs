using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using PetsProject.Server.Query.LoginQuery;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PetsProject.Server.AuthController
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogin _loginService;
        //private readonly UserManager<IdentityUser> _userManager;
        // private readonly SignInManager<IdentityUser> _signInManager;


        public AuthController(ILogin loginService)
        //UserManager<IdentityUser> userManager, 
        //SignInManager<IdentityUser> signInManager)
        {
            _loginService = loginService;
            // _userManager = userManager;
            // _signInManager = signInManager;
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

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            /* var redirectUrl = Url.Action("GoogleResponse", "Auth");
             var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", redirectUrl);
             properties.Parameters["scope"] = "openid profile email";
             return Challenge(properties, "Google");*/
            var redirectUrl = Url.Action("GoogleResponse", "Auth");
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            properties.Parameters["scope"] = "openid profile email";
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet("google-response")]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync("Google");
            if (!result.Succeeded)
            {
                return BadRequest("Authentification error");
            }
            var claims = result.Principal.Identities?
                .FirstOrDefault()?.Claims.Select(claim => new ClaimsGoogle(claim.Issuer, claim.OriginalIssuer, claim.Type, claim.Value)
                { });
            // var claimsReserv = result.Principal.Claims.Select(claim => new Claim(claim.Type, claim.Value)).ToList();


            var emailClaim = claims.FirstOrDefault(claim => claim.Type == ClaimTypes.Email)?.Value;
            if (emailClaim == null)
            {
                return BadRequest("Email not available");
            }

            var jwtToken = await _loginService.OAuthLoginAsync(emailClaim, claims);
            // твоя логика обработки авторизации через Google

            return Ok(new { Token = jwtToken });
        }

        [HttpPost("oauthlogin")]
        public async Task<ActionResult<string>> OAuthLogin([FromBody] string email)
        {
            var response = await _loginService.OAuthLoginAsync(email, null);
            return Ok(new
            {
                Token = response
            }
                      );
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
}