using PetsProject.Server.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Server.Models
{
    public class AnimalType
    {
        [Key]
        public long AnimalTypeId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public required string Description { get; set; }

        public ICollection<Animal> Animals { get; set; }

        public static readonly List<AnimalType> PredefinedTypes =
        [
            new AnimalType { AnimalTypeId = 1, Description = "Cat" },
            new AnimalType { AnimalTypeId = 2, Description = "Dog" },
            new AnimalType { AnimalTypeId = 3, Description = "Snake" },
            new AnimalType { AnimalTypeId = 4, Description = "Humster" },
        ];
    }
}
