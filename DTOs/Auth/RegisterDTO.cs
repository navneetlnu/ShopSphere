namespace ShopSphere.DTOs.Auth
{
    public class RegisterDTO
    {
        /*--------DTO help seperate Input / Output from database models--------*/


        public string Name { get; set; }  = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
