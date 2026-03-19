using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Dispute
    {
        [Key] 
        public int DisputeID { get; set; }

        [ForeignKey("Order")]
        public int OrderID { get; set; }

        public string RaisedBy { get; set; }  = string.Empty;
        public string Issue { get; set; }  = string.Empty;
        public string Status { get; set; } = string.Empty;


        /*-----------------------Navigation Properties-------------------*/

        public Order? Order { get; set; }
    }
}