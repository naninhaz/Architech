using Microsoft.EntityFrameworkCore;
using architech.Models;

namespace architech.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Documento> Documentos { get; set; } = null!;
        public DbSet<Categoria> Categorias { get; set; } = null!;
    }
}
