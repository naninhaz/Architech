using System.Collections.Generic;

namespace architech.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public List<Documento>? Documentos { get; set; } = new List<Documento>();
    }
}
