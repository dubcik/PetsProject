using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Persistence.Models
{
    [Display(Name = "User Role")]
    public class UserRole : IEntity
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public required string RoleName { get; set; }

        [Column(TypeName = "nvarchar(255)")]
        public required string Description { get; set; }

        public ICollection<User> Users { get; set; }

        public static List<UserRole> PredefinedRoles = new List<UserRole>
    {
        new UserRole { Id = 1, RoleName = "Admin", Description = "Admin" },
        new UserRole { Id = 2, RoleName = "Manager", Description = "Manager" },
    };
    }
}
