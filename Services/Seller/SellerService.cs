using Microsoft.EntityFrameworkCore;
using ShopSphere.Data;
using ShopSphere.DTOs.Seller;
using ShopSphere.Models;

namespace ShopSphere.Services.Seller
{
    public class SellerService : ISellerService
    {
        private readonly ShopSphereDbContext _context;

        public SellerService(ShopSphereDbContext context)
        {
            _context = context;
        }

        // Admin Registers Seller
        public async Task<SellerResponseDTO> RegisterSeller(SellerRegisterDTO dto)
        {
            var seller = new ShopSphere.Models.Seller // Compiler sees Seller -> namespace --------- insted of Seller -> Model Class
            {
                UserID = dto.UserID,
                GSTNumber = dto.GSTNumber,
                StoreName = dto.StoreName,
                ComplianceStatus = "Pending"
            };

            _context.Sellers.Add(seller);
            await _context.SaveChangesAsync();

            return new SellerResponseDTO
            {
                SellerID = seller.SellerID,
                UserID = seller.UserID,
                GSTNumber = seller.GSTNumber,
                StoreName=seller.StoreName,
                ComplianceStatus=seller.ComplianceStatus
            };
        }

        // Get all Sellers
        public async Task<List<SellerResponseDTO>> GetAllSellers()
        {
            return await _context.Sellers
                .Select(s => new SellerResponseDTO
                {
                    SellerID = s.SellerID,
                    UserID = s.UserID,
                    GSTNumber = s.GSTNumber,
                    StoreName = s.StoreName,
                    ComplianceStatus = s.ComplianceStatus
                })
                .ToListAsync();
        }

        // Get all stores of a seller
        public async Task<List<StoreResponseDTO>> GetSellerStores(int sellerId)
        {
            var stores = await _context.SellerStores
                .Where(s => s.SellerID == sellerId)
                .Select(s => new StoreResponseDTO
                {
                    StoreID = s.SellerID,
                    SellerID = s.SellerID,
                    CategoryFocus = s.CategoryFocus,
                    Rating = s.Rating,
                    Status = s.Status
                })
                .ToListAsync();
            return stores;
        }


        // Create a Store for seller
        public async Task<StoreResponseDTO> CreateStore(CreateStoreDTO dto)
        {
            var store = new ShopSphere.Models.SellerStore // Compiler sees Seller -> namespace --------- insted of Seller -> Model Class
            {
                SellerID = dto.SellerID,
                CategoryFocus = dto.CategoryFocus,
                Rating = dto.Rating,
                Status = dto.Status
            };

            _context.SellerStores.Add(store);
            await _context.SaveChangesAsync();

            return new StoreResponseDTO
            {
                StoreID = store.StoreID,
                SellerID =store.SellerID,
                CategoryFocus = store.CategoryFocus,
                Rating = store.Rating,
                Status = store.Status

            };
        }
    }
}