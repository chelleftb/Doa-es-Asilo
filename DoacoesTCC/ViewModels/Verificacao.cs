using System.ComponentModel.DataAnnotations;

namespace DoacoesTCC.ViewModels
{
    public class Verificacao
    {
        [Required(ErrorMessage ="Email necessário.")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
