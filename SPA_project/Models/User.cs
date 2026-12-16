using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPA_project.Data
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id_user")]
        public int Id { get; set; }

        [Column("role_id")]
        public int RoleId { get; set; }

        [Column("first_name")]
        public string? FirstName { get; set; } 

        [Column("last_name")]
        public string? LastName { get; set; } 

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("email")]
        public string? Email { get; set; } 

        [Column("password_hash")]
        public string? PasswordHash { get; set; } 

        [Column("birth_date")]
        public string? BirthDate { get; set; } 
    }
}