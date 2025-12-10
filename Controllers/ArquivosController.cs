using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using architech.Data;   // Namespace da Naninha
using architech.Models; // Namespace dos Modelos

namespace architech.Controllers
{
    public class ArquivosController : Controller
    {
        private readonly AppDbContext _db;

        // Construtor: Pega o banco de dados da Naninha
        public ArquivosController(AppDbContext context)
        {
            _db = context;
        }

        // TELA DE LISTAGEM (Index)
        public async Task<IActionResult> Index(string termoBusca)
        {
            var query = _db.Documentos.AsQueryable();

            if (!string.IsNullOrEmpty(termoBusca))
            {
                // Pesquisa pelo Nome ou Localização
                query = query.Where(d => 
                    (d.Nome != null && d.Nome.Contains(termoBusca)) || 
                    (d.Localizacao != null && d.Localizacao.Contains(termoBusca)));
                
                ViewData["BuscaAtual"] = termoBusca;
            }

            return View(await query.ToListAsync());
        }

        // TELA DE CADASTRO (Abrir Formulário)
        public IActionResult Create()
        {
            return View();
        }

        // TELA DE CADASTRO (Salvar no Banco)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Documento documento)
        {
            // Validação básica para garantir que salvamos algo útil
            if (string.IsNullOrEmpty(documento.Nome)) 
            {
                ModelState.AddModelError("Nome", "O Nome é obrigatório.");
            }

            if (ModelState.IsValid)
            {
                // Preenche o campo 'Titulo' antigo com o 'Nome' novo para garantir compatibilidade
                documento.Titulo = documento.Nome; 
                
                _db.Documentos.Add(documento);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documento);
        }
    }
}