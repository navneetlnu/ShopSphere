using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Product
    {
        [Key] 
        public int ProductID { get; set; }

        [ForeignKey("Seller")]
        public int SellerID { get; set; }

        [ForeignKey("Category")]
        public int CategoryID { get; set; }

        public string Name { get; set; }  = string.Empty;

        public string SKU { get; set; } = string.Empty;   // Stock Keeping Unit
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;  // Product Status (Active, Inactive)


        /*-----------------------Navigation Properties-------------------*/


        public Seller? Seller { get; set; }  

        public Category? Category { get; set; }

        public Inventory? Inventory { get; set; } 

        public ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}