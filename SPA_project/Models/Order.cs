using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SPA_project.Data
{
    [Table("order")] 
    public class Order
    {
        [Key]
        [Column("id_order")]
        public int Id { get; set; }

        [Column("client_id")]
        public int ClientId { get; set; }

        [Column("order_date")]
        public string OrderDate { get; set; }

        [Column("status")]
        public string Status { get; set; }

        [Column("total_price")]
        public double TotalPrice { get; set; }
    }
}