namespace ShopSphere.DTOs.Seller
{
    public class SellerResponseDTO
    {
       
        public int SellerID { get; set; }

        public int UserID { get; set; }

        public string GSTNumber { get; set; } = string.Empty;

        public string StoreName { get; set; } = string.Empty;

        public string ComplianceStatus { get; set; } = string.Empty;

    }
}
