using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Seller
    {

        [Key] 
        public int SellerID { get; set; }
        
        [ForeignKey("User")]
        public int UserID { get; set; }    // Link Seller to a user account

        [Required]
        public string GSTNumber { get; set; } = string.Empty;

        [Required]
        public string StoreName { get; set; } = string.Empty;

        [Required]
        public string ComplianceStatus { get; set; } = "Pending";  // (Pending, Approved, Suspended)


        /*-----------------------Navigation Properties-------------------*/ 


        public User? user { get; set; }

        public ICollection<SellerStore> SellerStores { get; set; } = new List<SellerStore>(); // One Seller can have many Stores
        public ICollection<Product> Products { get; set; } = new List<Product>(); //  One Seller can sell multiple products
        
    }
}