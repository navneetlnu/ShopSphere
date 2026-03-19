using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSphere.DTOs.Seller
{
    public class CreateStoreDTO
    {
        public int SellerID { get; set; }

        public string CategoryFocus { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string Status { get; set; } = string.Empty;

    }
}
