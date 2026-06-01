using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Website.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int CustomerId { get; set; }
        public string Status { get; set; } = "Pending";

        [ForeignKey("ProductId")]
        public  Product Product { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

    }

}
