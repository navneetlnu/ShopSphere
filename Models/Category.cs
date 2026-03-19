using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ShopSphere.Models
{
    public class Category
    {
        [Key] 
        public int CategoryID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;



        /*--------------Self referincing foreign key for SubCategories---------------*/

        [ForeignKey("ParentCategory")]
        public int? ParentCategoryID { get; set; }


        /*-----------------------Navigation Properties-------------------*/

        public Category? ParentCategory { get; set; }

        public ICollection<Category> SubCategories { get; set; } = new List<Category>(); // One Category can have multiple SubCategories

        public ICollection<Product> Products { get; set; } = new List<Product>(); // One category can have multiple products


        /* Using " = new List<Class>() " it means it does not give nullable reference error, it will start with empty list that is ready to use */
    }
}