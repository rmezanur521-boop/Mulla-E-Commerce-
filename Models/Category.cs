using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Website.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public List<Product> Product { get; set; }
    }
}
