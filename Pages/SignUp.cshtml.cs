using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace SignUpInRazorPages.Pages
{
    public class SingUpModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Поле Имя пользователя не должно быть пустым")]
        [MinLength(3, ErrorMessage = "Имя пользователя должно содержать не менее 3 символов")]
        public string UserName { get; set; } = null!;

        [BindProperty]
        [Required(ErrorMessage = "Поле Email не должно быть пустым")]
        public string Email { get; set; } = null!;

        [BindProperty]
        [Required(ErrorMessage = "Поле Пароль не должно быть пустым")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Пароль должен содержать не менее 6 символов")]
        public string Password { get; set; } = null!;

        [BindProperty]
        [Required(ErrorMessage = "Поле Пароль не должно быть пустым")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Пароль должен содержать не менее 6 символов")]
        [Compare(nameof(Password), ErrorMessage = "Пароли должны совпадать")]
        public string Password2 { get; set; } = null!;

        public string? Message { get; private set; }

        public void OnPost()
        {
            if (!ModelState.IsValid)
                return;
            Message = $"{UserName}, вы успешно зарегистрировались";
        }
    }
}
