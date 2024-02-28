using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Animal
{
    [Key]
    public int AnimalId { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(100)")]
    public string Name { get; set; }

    // Foreign Key for AnimalType
    public int AnimalTypeId { get; set; }

    // Navigation property for AnimalType
    [ForeignKey("AnimalTypeId")]
    public AnimalType AnimalType { get; set; }

    // Foreign Key for Client
    public int ClientId { get; set; }

    // Navigation property for Client
    [ForeignKey("ClientId")]
    public Client Client { get; set; }
}
