namespace architech.Models
{
    public class Documento
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }    
        public string? Descricao { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }
        public string? CaminhoArquivo { get; set; }
    }
}
