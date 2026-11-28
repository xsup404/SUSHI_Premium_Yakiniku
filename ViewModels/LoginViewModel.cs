using System.ComponentModel.DataAnnotations;

namespace SUSHI_Premium_Yakiniku.ViewModels;

public class LoginViewModel
{
    public string Username { get; set; } = "";
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
