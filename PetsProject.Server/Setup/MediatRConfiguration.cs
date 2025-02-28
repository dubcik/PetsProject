namespace PetsProject.Server.Setup
{
    public static class MediatRConfiguration
    {
        public static IServiceCollection AddMediatRConfiguration(this IServiceCollection services)
        {
            var assemblies = new[]
            {
                typeof(Handlers.Animals.GetAnimalsQueryHandler).Assembly,
                typeof(Handlers.AnimalType.GetAnimalTypesQueryHandler).Assembly,
                typeof(Handlers.Booking.GetBookingsQueryHandler).Assembly,
                typeof(Handlers.Client.GetClientsQueryHandler).Assembly,
                typeof(Handlers.Hotel.GetHotelsQueryHandler).Assembly,
                typeof(Handlers.HotelSpace.GetHotelSpacesQueryHandler).Assembly,
                typeof(Handlers.User.GetUsersQueryHandler).Assembly
            };

            foreach (var assembly in assemblies)
            {
                services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
            }

            return services;
        }
    }
}
