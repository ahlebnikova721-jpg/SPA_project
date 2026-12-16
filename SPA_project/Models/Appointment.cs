using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPA_project.Data
{
    [Table("appointments")]
    public class Appointment
    {
        [Key]
        [Column("id_appointments")]
        public int Id { get; set; }

        [Column("client_id")]
        public int ClientId { get; set; }

        [Column("master_id")]
        public int MasterId { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("total_price")]
        public double TotalPrice { get; set; }

        [Column("created_at")]
        public string CreatedAt { get; set; }
    }
}