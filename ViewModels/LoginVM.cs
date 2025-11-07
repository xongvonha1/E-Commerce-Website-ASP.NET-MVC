using System.ComponentModel.DataAnnotations;

namespace ECommerceMVC.ViewModels;

public class LoginVM
{
    [Display(Name = "Username(ID)")]
    [Required(ErrorMessage = "*Empty Username(ID)!")]
    [MaxLength(20, ErrorMessage = "Maximum 20 character")]
    public string UserName { get; set; }

    [Display(Name = "Password")]
    [Required(ErrorMessage = "*Empty Password!")]
    [DataType(DataType.Password)]
    public string Password{ get; set; }
}
