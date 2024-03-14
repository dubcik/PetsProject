using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Cryptography;

public class CustomerContext : DbContext
{
    public CustomerContext(DbContextOptions<CustomerContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Animal> Animals { get; set; }
    public DbSet<AnimalType> AnimalTypes { get; set; }
    public DbSet<HotelSpace> HotelSpaces { get; set; }
    public DbSet<Hotel> Hotel { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Booking> Booking { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        byte[] salt = GenerateSalt(); // Generate a salt for the user
        string password = "hashed-password!"; // This should be the actual password you want to hash

        // Hash the password with the generated salt
        string hashedPassword = HashPassword(password, salt);
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasData(new User
        {
            UserId = 1,
            Login = "admin",
            Email = "marius.bunescu@amdaris.com",
            // IMPORTANT: Ensure to hash your password before seeding
            Password = hashedPassword,//"0B0A3F4AE1B1013A1379FB3C2A9AEBE76E1B3320B1295C9D9BE34E0D99BFF844", // Use a real hashed password here 
            IsActive = true,
            FirstName = "Marius",
            LastName = "Bunescu",
            DateOfBirth = new DateTime(2002, 02, 15, 10, 30, 50),
            PhoneNumber = "+37300000000",
            RoleId = 1,
            Salt = salt
        });

        modelBuilder.Entity<User>().Property(u => u.Salt).HasColumnName("Salt");

        // Seed predefined AnimalTypes
        modelBuilder.Entity<AnimalType>().HasData(AnimalType.PredefinedTypes);

        modelBuilder.Entity<UserRole>().HasData(UserRole.PredefinedRoles);

        modelBuilder.Entity<Booking>()
           .HasOne(b => b.User)
           .WithMany()
           .HasForeignKey(b => b.UserId);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.HotelSpace)
            .WithMany()
            .HasForeignKey(b => b.HotelSpaceId);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Animal)
            .WithMany()
            .HasForeignKey(b => b.AnimalId);

    }

    public byte[] GenerateSalt()
    {
        byte[] salt = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }
        return salt;
    }

    public string HashPassword(string password, byte[] salt)
    {
        using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
        {
            byte[] hash = pbkdf2.GetBytes(32); 
            byte[] hashBytes = new byte[64]; 

            Array.Copy(salt, 0, hashBytes, 0, 32);
            Array.Copy(hash, 0, hashBytes, 32, 32);

            // Convert to Base64 for storing in the database
            return Convert.ToBase64String(hashBytes);
        }
    }
}
