using PetsProject.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetsProject.Server.Models
{
    public class UserRole
    {
        [Key]
        public long RoleId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string RoleName { get; set; }

        [Column(TypeName = "nvarchar(255)")]
        public string Description { get; set; }

        public ICollection<User> Users { get; set; }

        public static List<UserRole> PredefinedRoles = new List<UserRole>
    {
        new UserRole { RoleId = 1, RoleName = "Admin", Description = "Admin" },
        new UserRole { RoleId = 2, RoleName = "Manager", Description = "Manager" },
    };
    }
}
