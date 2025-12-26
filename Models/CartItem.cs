using System.ComponentModel.DataAnnotations;

namespace Store.Models;

public class CartItem
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = "";

    [Required]
    public int ProductId { get; set; }

    public int Quantity { get; set; } = 1;

    public Product? Product { get; set; }
}
