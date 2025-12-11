using System.ComponentModel.DataAnnotations;

namespace DoacoesTCC.ViewModels
{
    public class MudarSenha
    {
        [Required(ErrorMessage ="Email necessário")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage ="Senha necessária")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "Sua senha deve conter no mínimo 8 caracteres")]
        [DataType(DataType.Password)]
        [Display(Name ="Nova Senha")]
        [Compare("ConfirmarSenha", ErrorMessage ="Senha não combina")]
        public string NovaSenha { get; set; }

        [Required(ErrorMessage ="É necessário confirmar a senha")]
        [DataType (DataType.Password)]
        [Display(Name ="Confirmar Nova Senha")]
        public string ConfirmarSenha { get; set; }
    }
}
