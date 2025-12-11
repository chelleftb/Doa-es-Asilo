using System.ComponentModel.DataAnnotations;

namespace DoacoesTCC.ViewModels
{
    public class Registro
    {
        [Required(ErrorMessage ="Nome necessário.")]

        public string Nome { get; set; }

        [Required(ErrorMessage ="Email necessário.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage ="Senha necessária.")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "Sua senha deve conter no mínimo 8 caracteres")]
        [DataType(DataType.Password)]
        [Compare("ConfirmarSenha", ErrorMessage = "A senha não combina.")]
        public string Senha { get; set; }

        [Required(ErrorMessage ="É necessário confirmar sua senha.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Senha")]
        public string ConfirmarSenha { get; set; }

    }
}
