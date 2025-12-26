using System.ComponentModel.DataAnnotations;

namespace Store.Models;

public class Product
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(10)]
    public string Size { get; set; } = "";

    [Required]
    public decimal Price { get; set; }

    // مسیر عکس ذخیره‌شده
    public string? ImagePath { get; set; }
}
