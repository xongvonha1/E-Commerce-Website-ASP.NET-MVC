using System.ComponentModel.DataAnnotations;

namespace ECommerceMVC.ViewModels;

public class RegisterVM
{
    [Display(Name = "Username(ID)")]
    [Required(ErrorMessage = "*")]
    [MaxLength(20, ErrorMessage = "Maximum 20 character")]
    public string MaKh { get; set; }

    [Display(Name ="Password")]
    [Required(ErrorMessage = "*")]
    [DataType(DataType.Password)]
    public string? MatKhau { get; set; }

    [Display(Name = "Fullname")]
    [Required(ErrorMessage = "*")]
    [MaxLength(50, ErrorMessage = "Maximum 50 character")]
    public string HoTen { get; set; }

    [Display(Name = "Gen")]
    public bool GioiTinh { get; set; } = true;

    [Display(Name = "Date of birth")]
    [Required(ErrorMessage = "*Poor boy")]
    [DataType(DataType.Date)]
    public DateTime? NgaySinh { get; set; }

    [Display(Name = "Address")]
    [MaxLength(60, ErrorMessage = "Maximum 60 character")]
    public string? DiaChi { get; set; }

    [Display(Name = "Phone Number")]
    [MaxLength(24, ErrorMessage = "Maximum 24 character")]
    [Required(ErrorMessage = "*Enter your Fuk*ng phone number")]
    [RegularExpression(@"0[98753]\d{8}", ErrorMessage = "Not corect form phone number in VN")]
    public string? DienThoai { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Not corect form Email. Please try again!")]
    [Required(ErrorMessage = "*You don't have an Email. Get out!")]
    public string Email { get; set; } = null!;

    [Display(Name = "Image")]
    public string? Hinh { get; set; }
}
