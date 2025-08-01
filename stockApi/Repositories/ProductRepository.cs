using Dapper;
using System.Data;
using stockApi;
using System.Data.SqlClient;

namespace ProductApi.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly SqlConnection _db;

    public ProductRepository(IConfiguration config)
    {
        _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
    }

    public async Task<IEnumerable<ProductOutput>> GetAllAsync()
    {
        var products = await _db.QueryAsync<ProductOutput>(
            "Products_GET_ALL",
            commandType: CommandType.StoredProcedure
        );
        return products;
    }

    public async Task<bool> CheckoutAsync(Dictionary<string, int> cart)
    {
        if (_db.State != ConnectionState.Open)
            await _db.OpenAsync();

        using var tran = _db.BeginTransaction();

        try
        {
            foreach (var item in cart)
            {
                await _db.ExecuteAsync(
                    "Stock_UPDATE",
                    new { ProductCode = item.Key, Qty = item.Value },
                    transaction: tran,
                    commandType: CommandType.StoredProcedure
                );
            }

            tran.Commit();
            return true;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

}
