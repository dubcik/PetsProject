
using Microsoft.Extensions.DependencyInjection;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Services;
using System.Reflection.Metadata.Ecma335;

namespace PetsProject.Persistence
{
    public static class Registration
    {
        public static IServiceCollection PersistenceInit(this IServiceCollection services)
        {
            services.AddScoped<IAnimalRepository, AnimalRepository>();
            //services.AddScoped(typeof(IAnimalRepository), (T) => { return (IAnimalRepository) new AnimalRepository(); });
            return services;
        }
    }
}
