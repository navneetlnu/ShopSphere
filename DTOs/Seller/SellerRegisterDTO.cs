namespace ShopSphere.DTOs.Seller
{
    public class SellerRegisterDTO
    {
        /*------------DTO Used when admin register a seller------------------*/

        // UserID of the seller
        public int UserID { get; set; }


        // GST No of Tax Identifier
        public string GSTNumber { get; set; } = string.Empty;

        public string StoreName { get; set; } = string.Empty;
    }
}
