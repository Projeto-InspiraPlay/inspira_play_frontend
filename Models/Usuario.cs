using System.ComponentModel.DataAnnotations;

namespace InspiraPlayApp.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(255, ErrorMessage = "Nome deve ter no máximo 255 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email deve ser válido")]
        [StringLength(255, ErrorMessage = "Email deve ter no máximo 255 caracteres")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [StringLength(255, ErrorMessage = "Senha deve ter no máximo 255 caracteres")]
        public string Senha { get; set; } = string.Empty;

        [StringLength(5000, ErrorMessage = "URL da foto deve ter no máximo 5000 caracteres")]
        public string? Foto { get; set; } = string.Empty;
    }
}