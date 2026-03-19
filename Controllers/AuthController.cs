using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.DTOs.Auth;
using ShopSphere.Services.Auth;

namespace ShopSphere.Controllers
{
    // Base route for all API in this controller

    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // Service Interface reference
        private readonly IAuthService _authService;

        // Constructor Dependency Injection
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /*-------------------------API Endpoint for User Registration---------------------*/

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            // Call Service layer to register user

            var result = await _authService.Register(dto);
            if (result == null)
            {
                return BadRequest("Email/Phone already exixt");
            }

            return Ok(result);
        }

        /*---------------------------API Endpoint for User Login--------------------------------*/

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            // Call Service layer Login method

            var result = await _authService.Login(dto);

            if (result == null)
                return Unauthorized("Invalid credentials");

            return Ok(result);
        }

        /*---------------------------API Endpoint to get all Users----------------------------*/

        [Authorize(Roles = "Admin")]
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            // Callback service layer to fetch all user
            var users = await _authService.GetUsers();
            return Ok(users);
        }

        /*--------------------------Test Endpoint Only Admin Can Access----------------------*/
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-test")]
        public IActionResult AdminTest()
        {
            return Ok("Admin access granted");
        }
    }
}




/*----- How does [Authorize(Roles="Admin")] work with JWT?
 * 
Answer: When a JWT token is validated, ASP.NET Core extracts the claims from the token and attaches 
them to HttpContext.User. If the token contains a role claim (ClaimTypes.Role), the authorization 
middleware checks that claim against the role specified in [Authorize(Roles="Admin")]. If the role matches, 
the request is allowed; otherwise, it returns 403 Forbidden.
 */