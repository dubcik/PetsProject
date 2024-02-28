using PetsProject.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class UserRole
{
    [Key]
    public int RoleId { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(100)")]
    public string RoleName { get; set; }

    [Column(TypeName = "nvarchar(255)")]
    public string Description { get; set; }

    // Navigation properties
    public ICollection<User> Users { get; set; } // Assuming one role can be assigned to many users
}
