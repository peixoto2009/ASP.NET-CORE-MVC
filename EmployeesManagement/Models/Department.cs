using System.ComponentModel.DataAnnotations;
namespace DepartmentsManagement.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "a Localização é obrigatória.")]
        [StringLength(100, MinimumLength = 3)]
        public string Localizacao { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }
}