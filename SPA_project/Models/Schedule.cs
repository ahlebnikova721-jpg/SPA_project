using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SPA_project.Models
{
    [Table("schedule")]
    public class Schedule
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("master_id")]
        public int MasterId { get; set; }
        [Column("work_date")]
        public string WorkDate { get; set; }
        [Column("start_time")]
        public string StartTime { get; set; }
        [Column("end_time")]
        public string EndTime { get; set; }
        [Column("client_id")]
        public int? ClientId { get; set; }
        [Column("appointment_id")]
        public int? AppointmentId { get; set; }
        [Column("status")]
        public string Status { get; set; }
    }
}
