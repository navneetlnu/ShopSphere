using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.DTOs.Seller;
using ShopSphere.Services.Seller;

namespace ShopSphere.Controllers
{
    [Route("api/seller")]
    [ApiController]
    public class SellerController : ControllerBase
    {
        private readonly ISellerService _sellerService;

        public SellerController(ISellerService sellerService)
        {
            _sellerService = sellerService;
        }

        // Admin registers seller
        [Authorize(Roles = "Admin")]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterSeller(SellerRegisterDTO dto)
        {
            var result = await _sellerService.RegisterSeller(dto);

            return Ok(result);
        }

        // Admin can see all sellers
        [Authorize(Roles = "Admin")]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllSellers()
        {
            var sellers = await _sellerService.GetAllSellers();

            return Ok(sellers);
        }

        // Get Stores of a seller
        [Authorize]
        [HttpGet("{sellerId}/stores")]
        public async Task<IActionResult> GetSellerStores(int sellerId)
        {
            var stores = await _sellerService.GetSellerStores(sellerId);

            return Ok(stores);
        }

    }
}