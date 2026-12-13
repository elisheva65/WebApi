using Repository;
using Repository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        ICategoryRepository repository;

        public CategoryService(ICategoryRepository repository)
        {
            this.repository = repository;
        }
        public async Task<IEnumerable<Category>> GetCategories()
        {
            return await repository.GetCategories();
        }
    }
}
