using ProductCategoryMVC.Models;

namespace ProductCategoryMVC.Data
{
    public class SeedData
    {
        //Gia lap csdl voi 2 category 
        public static List<Category> Category = new List<Category>
        {
            new Category { CategoryId = 1, CategoryName = "Electronics" },
            new Category { CategoryId = 2, CategoryName = "Boooks" },
            new Category { CategoryId = 3, CategoryName = "Clothing" }
        };
        public static List<Product> Product = new List<Product>
        {
            new Product { ProductId = 1, ProductName = "Laptop", ProductPrice = 999.99m, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "Smartphone", ProductPrice = 499.99m, CategoryId = 1 },
            new Product { ProductId = 3, ProductName = "Novel", ProductPrice = 19.99m, CategoryId = 2 },
            new Product { ProductId = 4, ProductName = "Text book", ProductPrice = 59.99m, CategoryId = 2 },
     
        };

    }
}
