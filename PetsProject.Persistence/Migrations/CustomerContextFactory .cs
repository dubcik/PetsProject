using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PetsProject.Persistence.Migrations
{
    public class CustomerContextFactory : IDesignTimeDbContextFactory<CustomerContext>
    {
        private readonly IConfiguration _configuration;
        public CustomerContextFactory(IConfigurationRoot configuration) 
        {
            _configuration = configuration;
        }
        public CustomerContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<CustomerContext>();
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            builder.UseSqlServer(connectionString);

            return new CustomerContext(builder.Options);
        }
    }
}
