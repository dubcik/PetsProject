using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.AbstractPersistence.Dtos
{
    public class AnimalFullDto
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string Name { get; set; }

        // Navigation property for AnimalType
        [ForeignKey("AnimalTypeId")]
        public AnimalTypeDto AnimalType { get; set; }

        // Navigation property for Client
        [ForeignKey("ClientId")]
        public ClientDto Client { get; set; }
    }
}