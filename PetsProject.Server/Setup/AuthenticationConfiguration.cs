using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PetsProject.Server.Query.Token;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace PetsProject.Server.Setup
{
    public static class AuthenticationConfiguration
    {
        public static IServiceCollection AddAuthenticationConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = configuration["Jwt:Issuer"],
                        ValidAudience = configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = context =>
                        {
                            var tokenId = context?.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                            if (TokenBlacklist.IsTokenBlacklisted(tokenId))
                            {
                                context?.Fail("Token has been invalidated");
                            }
                            return Task.CompletedTask;
                        }
                    };
                })
                .AddGoogle(options =>
                {
                    IConfigurationSection googleAuthNSection = configuration.GetSection("Authentication:Google");
                    options.ClientId = googleAuthNSection["ClientId"] ?? throw new Exception("ClientId cannot be null");
                    options.ClientSecret = googleAuthNSection["ClientSecret"] ?? throw new Exception("ClientSecret cannot be null");
                    options.CallbackPath = "/signin-google";
                });
            return services;
        }
    }
}
