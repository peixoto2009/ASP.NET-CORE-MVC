using System.ComponentModel.DataAnnotations;
namespace CargosManagement.Models
{
    public class Cargo
    {

        [Required(ErrorMessage = "O Texto é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Texto { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }
}