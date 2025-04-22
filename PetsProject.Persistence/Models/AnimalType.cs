using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Persistence.Models
{
    [Display(Name = "Animal Type")]
    public class AnimalType : IEntity
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public required string Description { get; set; }

        public ICollection<Animal> Animals { get; set; }

        public static readonly List<AnimalType> PredefinedTypes =
        [
            new AnimalType { Id = 1, Description = "Cat" },
            new AnimalType { Id = 2, Description = "Dog" },
            new AnimalType { Id = 3, Description = "Snake" },
            new AnimalType { Id = 4, Description = "Humster" },
        ];
    }
}
