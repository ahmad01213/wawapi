
namespace wawapi.Models
{
    public class Banner
    {
        public int Id { get; set; }
        public string Image { get; set; }
        public string Link { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}