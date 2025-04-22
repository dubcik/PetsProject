using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Persistence.Models
{
    [Display(Name = "Animal")]
    public class Animal : IEntity
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string Name { get; set; }

        //codename

        // Foreign Key for AnimalType
        public long AnimalTypeId { get; set; }

        // Navigation property for AnimalType
        [ForeignKey("AnimalTypeId")]
        public AnimalType AnimalType { get; set; }

        // Foreign Key for Client
        public long ClientId { get; set; }

        // Navigation property for Client
        [ForeignKey("ClientId")]
        public Client Client { get; set; }
    }
}