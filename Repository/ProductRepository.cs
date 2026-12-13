using Microsoft.EntityFrameworkCore;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class ProductRepository : IProductRepository
    {
        _8966_shopContext _context;
        public ProductRepository(_8966_shopContext context)
        {
            _context = context;
        }

        public async Task<(List<Product> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int?[] categoryids, int minprice, int maxprice)
        {
            var query = _context.Products.Where(product =>
            (desc == null ? (true) : (product.Description.Contains(desc)))
            && (minprice == null ? (true) : (product.Price >= minprice))
            && (maxprice == null ? (true) : (product.Price <= maxprice))
            && ((categoryids.Length == 0) ? (true) : (categoryids.Contains(product.CategoryId))))
                .OrderBy(product => product.Price);

            Console.WriteLine(query.ToQueryString());
            List<Product> products = await query.Skip((position - 1) * skip)
                .Take(skip).Include(product => product.Category).ToListAsync();
            var total = await query.CountAsync();
            return (products, total);
        }

    }
}
