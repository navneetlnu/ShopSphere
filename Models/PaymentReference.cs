using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class PaymentReference
    {
        [Key] 
        public int PaymentRefID { get; set; }

        [ForeignKey("Order")]
        public int OrderID { get; set; }
        public decimal Amount { get; set; }
        public string Method { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;



        /*-----------------------Navigation Properties-------------------*/

        public Order? Order { get; set; }


    }
}