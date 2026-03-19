using ShopSphere.DTOs.Seller;

namespace ShopSphere.Services.Seller
{
    public interface ISellerService
    {
        Task<SellerResponseDTO> RegisterSeller(SellerRegisterDTO dto);

        Task<List<SellerResponseDTO>> GetAllSellers();

        Task<List<StoreResponseDTO>> GetSellerStores(int sellerId);

        Task<StoreResponseDTO> CreateStore(CreateStoreDTO dto);

    }
}
