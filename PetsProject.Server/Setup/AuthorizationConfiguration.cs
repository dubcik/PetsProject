namespace PetsProject.Server.Setup
{
    public static class AuthorizationConfiguration
    {
        public static IServiceCollection AddAuthorizationConfiguration(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy("UserPolicy", policy => policy.RequireClaim("role", "User"));
                options.AddPolicy("AdminPolicy", policy => policy.RequireClaim("role", "Admin"));
            });

            return services;
        }
    }
}
