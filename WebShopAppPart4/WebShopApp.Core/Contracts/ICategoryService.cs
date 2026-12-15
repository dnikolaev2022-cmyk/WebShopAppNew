using System;
using System.Collections.Generic;

using WebShopApp.Infrastructure.Data.Domain;

namespace WebShopApp.Core.Contracts
{
    public interface ICategoryService
    {
        List<Category> GetCategories();

        Category? GetCategoryById(int categoryId);

        List<Product> GetProductsByCategory(int categoryId);
    }
}