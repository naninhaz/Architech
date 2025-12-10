using Microsoft.EntityFrameworkCore;
using architech.Models; // Importante para reconhecer 'Documento' e 'Sensor'

namespace architech.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // Tabela de Arquivos (Já existia)
        public DbSet<Documento> Documentos { get; set; } = null!;

        // --- NOVA TABELA (Para o Monitoramento Real) ---
        public DbSet<Sensor> Sensores { get; set; } = null!;

        // Tabela de Categorias (Original da Naninha, mantemos para não quebrar)
        public DbSet<Categoria> Categorias { get; set; } = null!;
    }
}