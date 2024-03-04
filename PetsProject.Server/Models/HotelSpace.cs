using PetsProject.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class HotelSpace
{
    [Key]
    public int HotelSpaceId { get; set; }


    [ForeignKey("HotelId")]
    public Hotel Hotel { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(200)")]
    public string HotelName { get; set; }

    [Required]
    [Column(TypeName = "nvarchar(100)")]
    public string SpaceName { get; set; }

    [Required]
    public int TotalCapacity { get; set; }

    public int OccupiedSpaces { get; set; }

    [NotMapped] // This attribute prevents EF from trying to map this property to the database
    public int FreeSpaces => TotalCapacity - OccupiedSpaces;

    // Optionally, if there are different types of spaces
    public int AnimalTypeId { get; set; }
    [ForeignKey("AnimalTypeId")]
    public AnimalType AnimalType { get; set; }

    public int CreatedById { get; set; }

    [ForeignKey("CreatedById")]
    public User CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int LastModifiedById { get; set; }

    [ForeignKey("LastModifiedById")]
    public User LastModifiedBy { get; set; }

    public DateTime? LastModifiedDate { get; set; }

}
