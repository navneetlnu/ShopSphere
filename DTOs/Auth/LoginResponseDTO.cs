namespace ShopSphere.DTOs.Auth
{

    /*-----------------------Return response after successful login------------------*/

    public class LoginResponseDTO
    {
        public int UserID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = null!;

    }
}
