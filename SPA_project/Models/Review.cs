using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SPA_project.Models
{
    [Table("reviews")]
    public class Review
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("client_id")]
        public int ClientId { get; set; }
        [Column("master_id")]
        public int? MasterId { get; set; }

        [Column("service_id")] 
        public int? ServiceId { get; set; }

        [Column("rating")]
        public int Rating { get; set; }
        [Column("comment")]
        public string Comment { get; set; }
        [Column("create_at")]
        public string CreateAt { get; set; }
    }
}