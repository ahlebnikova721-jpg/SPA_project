using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPA_project.Data
{
    [Table("roles")]
    public class Role
    {
        [Key]
        [Column("id_roles")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }
    }
}