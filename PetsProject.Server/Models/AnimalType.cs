using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class AnimalType
{
    [Key]
    public int AnimalTypeId { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(200)")]
    public required string Description { get; set; }

    public ICollection<Animal> Animals { get; set; }

    public static List<AnimalType> PredefinedTypes =
    [
        new AnimalType { AnimalTypeId = 1, Description = "Cat" },
        new AnimalType { AnimalTypeId = 2, Description = "Dog" },
        new AnimalType { AnimalTypeId = 3, Description = "Snake" },
        new AnimalType { AnimalTypeId = 4, Description = "Humster" },
    ];
}
