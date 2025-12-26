using System.ComponentModel.DataAnnotations;

namespace Store.Models.ViewModels;

public class RegisterViewModel
{
    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string FullName { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password)]
    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = "";
}
