using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Refund
    {
        [Key] 
        public int RefundID { get; set; }


        [ForeignKey("ReturnRequest")]
        public int ReturnID { get; set; }

        public decimal Amount { get; set; }
        public DateTime ProcessedDate { get; set; }
        public string Status { get; set; } = string.Empty;

        /*-----------------------Navigation Properties-------------------*/

        public ReturnRequest? ReturnRequest { get; set; }
    }
}