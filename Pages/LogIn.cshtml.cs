using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace SignUpInRazorPages.Pages
{
    public class LogInModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Поле Имя пользователя не должно быть пустым")]
        public string UserName { get; set; } = null!;

        [BindProperty]
        [Required(ErrorMessage = "Поле Пароль не должно быть пустым")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public string? Message { get; private set; }

        public void OnPost()
        {
            if (!ModelState.IsValid)
                return;
            Message = $"{UserName}, вы успешно вошли в систему";
        }
    }
}
