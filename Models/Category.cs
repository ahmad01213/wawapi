namespace wawapi.Models
{
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int? ParentCategoryId { get; set; }
    public string Image { get; set; } // Base64 string for the category image
    public DateTime CreatedAt { get; set; }=DateTime.Now;
    }
}