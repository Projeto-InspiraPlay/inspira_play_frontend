using System.ComponentModel.DataAnnotations;

namespace InspiraPlayApp.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Descrição é obrigatória")]
        [StringLength(255, ErrorMessage = "Descrição deve ter no máximo 255 caracteres")]
        public string Descricao { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}