using System.ComponentModel.DataAnnotations.Schema;

namespace SPA_project.Data
{
    [Table("order_items")]
    public class OrderItem
    {
        [Column("order_id")]
        public int OrderId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("price_at_time")]
        public double PriceAtTime { get; set; }
    }
}