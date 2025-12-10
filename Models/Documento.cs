using System.ComponentModel.DataAnnotations;

namespace architech.Models
{
    public class Documento
    {
        public int Id { get; set; }

        [Display(Name = "Nome do Arquivo")]
        public string? Nome { get; set; } // O Victor chamava de 'Nome', a Naninhaz de 'Titulo'

        public string? Localizacao { get; set; } // Novo (do Victor)
        public string? Tipo { get; set; }        // Novo (do Victor)
        public string? TextoExtraido { get; set; } // Novo (IA)

        // Campos antigos da Naninhaz (opcionais)
        public string? Descricao { get; set; }
        public string? CaminhoArquivo { get; set; }
        public int? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
    }
}