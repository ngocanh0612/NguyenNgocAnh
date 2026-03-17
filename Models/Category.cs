using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace ProductCategoryMVC.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public ICollection<Product>? Products { get; set; }//Hoac co the su dung danh sach List<Product> thay vi ICollection<Product>

    }
}
