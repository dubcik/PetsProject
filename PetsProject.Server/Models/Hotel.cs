using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PetsProject.Server.Models
{
    public class Hotel
    {
        [Key]
        public long HotelId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public string HotelName { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public string Description { get; set; }
    }
}
