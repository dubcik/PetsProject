//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;
//using Microsoft.Extensions.Configuration;
//using System.IO;

//public class CustomerContextFactory : IDesignTimeDbContextFactory<CustomerContext>
//{
//    public CustomerContext CreateDbContext(string[] args)
//    {
//        IConfigurationRoot configuration = new ConfigurationBuilder()
//            .SetBasePath(Directory.GetCurrentDirectory())
//            .AddJsonFile("appsettings.json")
//            .Build();

//        var builder = new DbContextOptionsBuilder<CustomerContext>();
//        var connectionString = configuration.GetConnectionString("DefaultConnection");

//        builder.UseSqlServer(connectionString);

//        return new CustomerContext(builder.Options);
//    }
//}
