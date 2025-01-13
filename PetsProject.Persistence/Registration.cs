
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.Repositories;

namespace PetsProject.Persistence
{
    public static class Registration
    {
        public static IServiceCollection PersistenceInit(this IServiceCollection services, IConfiguration builder)
        {
            services.AddDbContext<CustomerContext>(options =>
                options.UseSqlServer(builder.GetConnectionString("DefaultConnection")));

            services.AddScoped<IAnimalRepository, AnimalRepository>();
            services.AddScoped<IAnimalTypeRepository, AnimalTypeRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IBookingRepository, BookingRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IHotelRepository, HotelRepository>();
            services.AddScoped<IHotelSpaceRepository, HotelSpaceRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            //services.AddScoped(typeof(IAnimalRepository), (T) => { return (IAnimalRepository) new AnimalRepository(); });

            return services;
        }
    }
}
