using Repository.Models;

namespace Services
{
    public interface IProductService
    {
        Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int minprice, int maxprice);
    }
}