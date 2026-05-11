using System.ComponentModel.DataAnnotations.Schema;
namespace AdminPanelApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        public bool IsDeleted { get; set; }
        public List<Product>? Products { get; set; }
    }
}
