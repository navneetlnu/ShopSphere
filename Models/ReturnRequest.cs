using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class ReturnRequest
    {
        [Key] 
        public int ReturnID { get; set; }

        [ForeignKey("Order")]
        public int OrderID { get; set; }

        public string Reason { get; set; } = string.Empty;  
        public DateTime RequestedDate { get; set; }
        public string Status { get; set; } = string.Empty;


        /*-----------------------Navigation Properties-------------------*/

        public Order? Order { get; set; }
    }
}