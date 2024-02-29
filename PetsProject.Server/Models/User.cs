using System;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace PetsProject.Server.Models
{
    public class User 
    {
        [Key]
        public int UserId { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string Email { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public required string Login { set; get; }

        [Required]
        [Column(TypeName = "nvarchar(200)")]
        public required string Password { set; get; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string FirstName { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(100)")]
        public string LastName { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        public bool IsActive { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string PhoneNumber { get; set; }

        [Required]
        public int RoleId { get; set; }

        public UserRole Role { get; set; }

        public void HashPassword(string password)
        {
            // Generate a more secure salt using RandomNumberGenerator
            byte[] salt = new byte[32]; // Increased salt size for additional security
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Using a higher iteration count and a larger hash size with SHA-256
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32); // Using SHA-256 output size
                byte[] hashBytes = new byte[64]; // 32 for salt + 32 for hash

                // Combine salt and hash
                Array.Copy(salt, 0, hashBytes, 0, 32);
                Array.Copy(hash, 0, hashBytes, 32, 32);

                // Convert to Base64 for storing in the database
                this.Password = Convert.ToBase64String(hashBytes);
            }
        }

        public bool VerifyPassword(string password)
        {
            // Retrieve the salt and hash from the database
            byte[] hashBytes = Convert.FromBase64String(this.Password);
            byte[] salt = new byte[32]; // Adjusted to the new salt size
            Array.Copy(hashBytes, 0, salt, 0, 32);

            // Use the same hash algorithm, iteration count, and hash size during verification
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hashToVerify = pbkdf2.GetBytes(32); // Adjusted to the new hash size

                // Ensure the comparison is done securely
                return SecureCompare(hashBytes, hashToVerify, 32);
            }
        }

        private bool SecureCompare(byte[] hashBytes, byte[] hashToVerify, int offset)
        {
            // Assumes the first 'offset' bytes of hashBytes are the salt
            bool result = true;
            for (int i = 0; i < hashToVerify.Length; i++)
            {
                if (hashBytes[i + offset] != hashToVerify[i])
                    result = false; // Don't return early to ensure constant time
            }
            return result;
        }

    }
}
