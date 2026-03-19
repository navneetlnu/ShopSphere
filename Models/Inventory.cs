using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.Models
{
    public class Inventory
    {
        [Key] 
        public int InventoryID { get; set; }


        [ForeignKey("Product")]
        public int ProductID { get; set; }

        public int AvailableQuantity { get; set; }  //Available Stock
        public int ReorderThreshold { get; set; } // Minimum stock threshold


        /*-----------------------Navigation Properties-------------------*/

        public Product? Product { get; set; }

    }
}