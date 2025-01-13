using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.AbstractPersistence.Dtos
{
    public class AnimalShortDto 
    {
        [Key]
        public long Id { get; set; } // can change to Id

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public required string Name { get; set; }

        // Foreign Key for AnimalType
        public long AnimalTypeId { get; set; }

        // Foreign Key for Client
        public long ClientId { get; set; }
    }
}