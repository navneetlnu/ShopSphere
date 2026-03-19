using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class ProductAttribute
    {
        [Key] 
        public int AttributeID { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }
        public string Name { get; set; } = string.Empty; // Attribute Name (Color, Size etc)
        public string Value { get; set; } = string.Empty; // Attribute Value (red, XL etc)


        /*-----------------------Navigation Properties-------------------*/

        public Product? Product { get; set; }
    }
}