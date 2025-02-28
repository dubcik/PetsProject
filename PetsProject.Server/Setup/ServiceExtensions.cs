using PetsProject.Server.Query.LoginQuery;
using PetsProject.Persistence;
using PetProject.Core;

namespace PetsProject.Server.Setup
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.PersistenceInit(configuration);
            services.CoreInit(configuration);

            services.AddScoped<ILogin, LoginService>();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigin",
                    builder => builder.WithOrigins("https://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            });

            return services;
        }
    }
}
