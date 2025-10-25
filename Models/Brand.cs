using System;
using System.ComponentModel.DataAnnotations;

namespace wawapi.Models
{
    public class Brand
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Brand name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Brand logo is required")]
        public string? Lgo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}