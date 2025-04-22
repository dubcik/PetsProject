using PetsProject.AbstractPersistence.Dtos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Persistence.Models
{
    [Display(Name = "Client")]
    public class Client : IEntity
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(20)")]
        public string IDNP { get; set; } // Assuming IDNP is a unique identifier

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string Surname { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(20)")]
        public string PhoneNumber { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public string Address { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime LastModifiedDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "nvarchar(100)")]
        public string VeterinarName { get; set; }

        [Column(TypeName = "nvarchar(20)")]
        public string VeterinarContact { get; set; }

        // Navigation property for Animals
        public ICollection<Animal>? Animals { get; set; }
    }
}
