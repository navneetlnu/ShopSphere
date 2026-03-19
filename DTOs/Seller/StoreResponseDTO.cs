namespace ShopSphere.DTOs.Seller
{
    public class StoreResponseDTO
    {
        public int StoreID { get; set; }

        public int SellerID { get; set; }

        public string CategoryFocus { get; set; } = string.Empty;

        public double Rating { get; set; }

        public string Status { get; set; } = string.Empty;

    }
}
