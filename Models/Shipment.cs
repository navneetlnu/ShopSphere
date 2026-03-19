using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Shipment
    {
        [Key]
        public int ShipmentID { get; set; }


        [ForeignKey("Order")]
        public int OrderID { get; set; }

        public string Carrier { get; set; } = string.Empty;
        public string TrackingNumber { get; set; } = string.Empty;
        public DateTime DispatchDate { get; set; }
        public DateTime DeliveryDate { get; set; } 
        public string Status { get; set; } = string.Empty;


        /*-----------------------Navigation Properties-------------------*/

        public Order? Order { get; set; }
    }
}