using ShopSphere.Models;

namespace ShopSphere.Services.Security
{
    public interface IJwtService
    {
        /*----------Interface for JWT Token generation--------------*/

        string GenerateToken(User user);
    }
}
