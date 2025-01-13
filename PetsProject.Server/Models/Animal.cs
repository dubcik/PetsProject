using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Server.Models
{
    public class Animal
    {
        [Key]
        public long AnimalId { get; set; } // can change to Id

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string Name { get; set; }

        // Foreign Key for UpdateBookingDto
        public long AnimalTypeId { get; set; }

        // Navigation property for UpdateBookingDto
        [ForeignKey("AnimalTypeId")]
        public AnimalType AnimalType { get; set; }

        // Foreign Key for Client
        public long ClientId { get; set; }

        // Navigation property for Client
        [ForeignKey("ClientId")]
        public Client Client { get; set; }
    }
}