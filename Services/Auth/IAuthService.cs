using ShopSphere.DTOs.Auth;

namespace ShopSphere.Services.Auth
{
    public interface IAuthService
    {

        /*---Task<> represents an asynchronous operation that will finish in the future and returns a result----*/
        /*---Task<xyz> A promise that will return type xyz later----*/

        Task<UserResponseDTO?> Register(RegisterDTO dto);  // We will return UserResponseDTO because it represents what we want to send back to the client, we can't return RegisterDTO because it contains password

        Task<LoginResponseDTO?> Login(LoginDTO dto);  // When login successfully the API should return user information

        Task<List<UserResponseDTO>> GetUsers();
    }
}
