using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetsProject.Core.Services;

namespace PetProject.Core
{
    public static class Registration
    {
        public static IServiceCollection CoreInit(this IServiceCollection services, IConfiguration builder)
        {
            services.AddScoped<IAnimalsReadService, AnimalsReadService>();
            services.AddScoped<IAnimalsWriteService, AnimalsWriteService>();

            services.AddScoped<IAnimalTypesReadService, AnimalTypesReadService>();
            services.AddScoped<IAnimalTypesWriteService, AnimalTypesWriteService>();

            services.AddScoped<IClientsReadService, ClientsReadService>();
            services.AddScoped<IClientsWriteService, ClientsWriteService>();

            services.AddScoped<IHotelsReadService, HotelsReadService>();
            services.AddScoped<IHotelsWriteService, HotelsWriteService>();

            services.AddScoped<IHotelSpacesReadService, HotelSpacesReadService>();
            services.AddScoped<IHotelSpacesWriteService, HotelSpacesWriteService>();

            services.AddScoped<IUsersReadService, UsersReadService>();
            services.AddScoped<IUsersWriteService, UsersWriteService>();

            services.AddScoped<IBookingsReadService, BookingsReadService>();
            services.AddScoped<IBookingsWriteService, BookingsWriteService>();

            return services;
        }
    }
}
