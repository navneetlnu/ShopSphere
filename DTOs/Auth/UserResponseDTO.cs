namespace ShopSphere.DTOs.Auth
{
    public class UserResponseDTO
    {  
        /*-----------This DTO will ensure we never send pasword back to the client*/

        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
