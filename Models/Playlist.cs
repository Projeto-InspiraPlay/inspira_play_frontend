using System.ComponentModel.DataAnnotations;

namespace InspiraPlayApp.Models
{
    public class Playlist
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100, ErrorMessage = "Nome deve ter no máximo 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        public int UsuarioID { get; set; }
        public Usuario? Usuario { get; set; }

        public DateTime DataCriacao { get; set; }
        public DateTime DataAtualizacao { get; set; }

        public List<ItemPlaylist> Itens { get; set; } = new List<ItemPlaylist>();
    }

    public class ItemPlaylist
    {
        public int Id { get; set; }
        public int PlaylistId { get; set; }
        public int ConteudoId { get; set; }
        public Conteudo? Conteudo { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataAtualizacao { get; set; }
    }
}