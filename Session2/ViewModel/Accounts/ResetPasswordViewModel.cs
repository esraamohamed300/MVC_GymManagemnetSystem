using System.ComponentModel.DataAnnotations;

namespace MVC.ViewModel.Accounts
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;

        [Required(ErrorMessage = "New Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = default!;
        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(nameof(NewPassword), ErrorMessage = "Confirm Password don't match")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
