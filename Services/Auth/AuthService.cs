using Microsoft.EntityFrameworkCore;
using ShopSphere.Data;
using ShopSphere.DTOs.Auth;
using ShopSphere.Models;
using ShopSphere.Services.Security;

namespace ShopSphere.Services.Auth
{
    /*-----This class implements the IAuthService interface, It contains the business logic for authentication-------*/
    public class AuthService : IAuthService
    {
        /*---------Database context variable , readonly = cannot be reassigned after initialization---------*/

        private readonly ShopSphereDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthService(ShopSphereDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }


        /*-------------------------------  REGISTER METHODS  ------------------------------*/

        public async Task<UserResponseDTO?> Register(RegisterDTO dto)
        { 
            
            /*-----------------------Check if email already exist in the database-------------------------------*/

            var existingEmail = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingEmail != null)
            {
                return null;  // email already exist
            }


            /*--------------------Check if Phone already exist in the database------------------------------*/

            var existingPhone = await _context.Users.FirstOrDefaultAsync(u => u.Phone == dto.Phone);

            if (existingPhone != null)
            {
                return null;  // Phone already exist
            }



            // Create a new User object using data from RegisterDTO

            var user = new User
            {
                Name = dto.Name,
                Role = dto.Role,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password
            };

            // Add the new User
            // Save the user to the database

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Return ResponseDTO (Without password)

            return new UserResponseDTO
            {
                UserID = user.UserID,
                Name = user.Name,
                Role = user.Role,
                Email = user.Email,
                Phone = user.Phone
            };
        }

        public async Task<LoginResponseDTO?> Login(LoginDTO dto)
        {
            //Search for user in Database with matching email and password 

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);
            
            // If no user found return null

            if (user == null)
                return null;

            // If login is Successful Generate JWT Token

            var token = _jwtService.GenerateToken(user);

            return new LoginResponseDTO
            {
                UserID = user.UserID,
                Name = user.Name,
                Role = user.Role,
                Token = token
            };
        }

        public async Task<List<UserResponseDTO>> GetUsers()
        {
            // Fetch all users from database and convert each user entity to UserResponseDTO

            return await _context.Users
                .Select(u => new UserResponseDTO
                {
                    UserID = u.UserID,
                    Name = u.Name,
                    Role = u.Role,
                    Email = u.Email,
                    Phone = u.Phone
                })
                .ToListAsync();        // Conver result into a list
        }
    }
}