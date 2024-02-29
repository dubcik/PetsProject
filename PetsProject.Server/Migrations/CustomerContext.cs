using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

public class CustomerContext : DbContext
{
    public CustomerContext(DbContextOptions<CustomerContext> options) : base(options) { }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Animal> Animals { get; set; }
    public DbSet<AnimalType> AnimalTypes { get; set; }
    public DbSet<HotelSpace> HotelSpaces { get; set; }
    public DbSet<User> User { get; set; }
    public DbSet<UserRole> UserRole { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed predefined AnimalTypes
        modelBuilder.Entity<AnimalType>().HasData(AnimalType.PredefinedTypes);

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
}
