using System.ComponentModel.DataAnnotations;

namespace Store.Models;

public class User
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; } = "";

    [Required, StringLength(100)]
    public string FullName { get; set; } = "";

    [Required, StringLength(200)]
    public string Password { get; set; } = "";
}
