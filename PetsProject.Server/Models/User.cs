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
        public long UserId { get; set; }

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
        public long RoleId { get; set; }

        public UserRole Role { get; set; }

        [Required]
        public byte[] Salt { get; set; }

        public void HashPassword(string password)
        {
            this.Salt = GenerateSalt();

            // Using a higher iteration count and a larger hash size with SHA-256
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, this.Salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32); // Using SHA-256 output size
                byte[] hashBytes = new byte[64]; // 32 for salt + 32 for hash

                // Combine salt and hash
                Array.Copy(this.Salt, 0, hashBytes, 0, 32);
                Array.Copy(hash, 0, hashBytes, 32, 32);

                // Convert to Base64 for storing in the database
                this.Password = Convert.ToBase64String(hashBytes);
            }
        }

        public bool VerifyPassword(string password)
        {
            byte[] salt = this.Salt;

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hashToVerify = pbkdf2.GetBytes(32);
                byte[] hashBytes = Convert.FromBase64String(this.Password);

                // Offset is not needed since we're not extracting salt from hashBytes
                return SecureCompare(hashBytes, hashToVerify, 32 /* Salt size */);
            }
        }

        private bool SecureCompare(byte[] hashBytes, byte[] hashToVerify, int saltSize)
        {
            bool result = true;
            for (int i = 0; i < hashToVerify.Length; i++)
            {
                if (hashBytes[i + saltSize] != hashToVerify[i])
                    result = false;
            }
            return result;
        }

        public byte[] GenerateSalt()
        {
            byte[] salt = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

    }
}
