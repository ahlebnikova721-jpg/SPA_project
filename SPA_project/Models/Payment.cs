using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SPA_project.Models
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("client_id")]
        public int ClientId { get; set; }
        [Column("appointment_id")]
        public int? AppointmentId { get; set; } 
        [Column("order_id")]
        public int? OrderId { get; set; }
        [Column("amount")]
        public double Amount { get; set; }
        [Column("payment_date")]
        public string PaymentDate { get; set; }
        [Column("method_id")]
        public int MethodId { get; set; }
        [Column("status_id")]
        public int StatusId { get; set; }
    }

}
