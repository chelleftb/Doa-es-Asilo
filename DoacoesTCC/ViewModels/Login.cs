using System.ComponentModel.DataAnnotations;

namespace DoacoesTCC.ViewModels
{
    public class Login
    {
        [Required(ErrorMessage = "Email necessário.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Senha necessária.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; }

        [Display(Name = "Lembrar?")]
        public bool RememberMe { get; set; }
    }
}
