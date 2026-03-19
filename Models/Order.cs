using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ShopSphere.Models
{
    public class Order
    {
        [Key] 
        public int OrderID { get; set; }


        [ForeignKey("User")]
        public int CustomerID { get; set; }


        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;  // Order Status


        /*-----------------------Navigation Properties-------------------*/

        public User? User { get; set; } // links the order to the User who placed 

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); // collection of items included in this order

        public PaymentReference? PaymentReference { get; set; }  // links to payment details for this order

        public Shipment? Shipment { get; set; } // links to shipment details

        public ICollection<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>(); // collection of return requests tied to this order

    }
}