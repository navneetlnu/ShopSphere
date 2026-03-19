using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopSphere.DTOs.Seller;
using ShopSphere.Services.Seller;

namespace ShopSphere.Controllers
{
    [Route("api/store")]    
    [ApiController]
    public class StoreController : ControllerBase
    {
        private readonly ISellerService _sellerService;

        public StoreController(ISellerService sellerService)
        {
            _sellerService = sellerService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        
        public async Task<IActionResult> CreateStore(CreateStoreDTO dto)
        {
            var result = await _sellerService.CreateStore(dto);

            return Ok(result);
        }
    }
}
