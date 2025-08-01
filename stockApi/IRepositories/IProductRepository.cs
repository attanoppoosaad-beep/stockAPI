using stockApi;

namespace ProductApi.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<ProductOutput>> GetAllAsync();
    Task<bool> CheckoutAsync(Dictionary<string, int> cart);
}
