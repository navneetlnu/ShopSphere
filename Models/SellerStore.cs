using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class SellerStore
    {
        [Key] 
        public int StoreID { get; set; }

        [ForeignKey("Seller")]
        public int SellerID { get; set; }

        [Required]
        public string CategoryFocus { get; set; } = string.Empty; // Category Specilization 
        public double Rating { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty; // Active / Inactive


        /*-----------------------Navigation Properties-------------------*/

        public Seller? Seller { get; set; }
    }
}