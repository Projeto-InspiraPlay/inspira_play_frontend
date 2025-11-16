using System.ComponentModel.DataAnnotations;

namespace InspiraPlayApp.Models
{
    public class Conteudo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Título é obrigatório")]
        [StringLength(200, ErrorMessage = "Título deve ter no máximo 200 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrição é obrigatória")]
        [StringLength(2000, ErrorMessage = "Descrição deve ter no máximo 2000 caracteres")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "URL da mídia é obrigatória")]
        [StringLength(5000, ErrorMessage = "URL da mídia deve ter no máximo 5000 caracteres")]
        public string UrlMidia { get; set; } = string.Empty;

        public int CategoriaID { get; set; }
        public Categoria? Categoria { get; set; }

        public int CriadorID { get; set; }
        public Criador? Criador { get; set; }

        public int UsuarioID { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime DataCriacao { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}