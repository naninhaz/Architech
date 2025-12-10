using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace architech.Models
{
    public class Documento
    {
        public int Id { get; set; }

        // --- CAMPOS NOVOS (Para as Telas do Victor funcionarem) ---
        
        [Display(Name = "Nome do Arquivo")]
        public string? Nome { get; set; } // O Victor usa 'Nome'

        [Display(Name = "Localização Física")]
        public string? Localizacao { get; set; } // Onde está guardado

        [Display(Name = "Tipo")]
        public string? Tipo { get; set; } // PDF, Imagem, etc.

        public string? TextoExtraido { get; set; } // Para a IA

        // --- CAMPOS ANTIGOS (Do Banco da Naninha) ---
        // Mantemos para compatibilidade
        public string? Titulo { get; set; }    
        public string? Descricao { get; set; }
        
        // Se quiseres manter a categoria, deixa assim. Se der erro, pode tirar o 'required'.
        public int? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        
        public string? CaminhoArquivo { get; set; }
    }
}