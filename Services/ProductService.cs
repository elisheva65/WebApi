using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class ProductService : IProductService
    {
        IProductRepository repository;

        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }
        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int minprice, int maxprice)
        {
            return await repository.GetProducts(position, skip, desc, categoryids, minprice, maxprice);
        }
    }
}
