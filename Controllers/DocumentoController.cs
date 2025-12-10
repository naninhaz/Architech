using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using architech.Data;
using architech.Models;

namespace architech.Controllers
{
    public class DocumentoController : Controller
    {
        private readonly AppDbContext _db;

        public DocumentoController(AppDbContext context)
        {
            _db = context;
        }

        // Listar documentos
        public async Task<IActionResult> Index()
        {
            var docs = await _db.Documentos
                .Include(d => d.Categoria)
                .ToListAsync();

            return View(docs);
        }

        // Detalhes
        public async Task<IActionResult> Detalhes(int id)
        {
            var doc = await _db.Documentos
                .Include(d => d.Categoria)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null)
                return NotFound();

            return View(doc);
        }

        // Criar documento (tela)
        public IActionResult Criar()
        {
            ViewBag.Categorias = new SelectList(_db.Categorias, "Id", "Nome");
            return View();
        }

        // Criar documento (salvar)
        [HttpPost]
        public async Task<IActionResult> Criar(Documento documento)
        {
            if (ModelState.IsValid)
            {
                _db.Documentos.Add(documento);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Categorias = new SelectList(_db.Categorias, "Id", "Nome");
            return View(documento);
        }

        // Editar documento (tela)
        public async Task<IActionResult> Editar(int id)
        {
            var doc = await _db.Documentos.FindAsync(id);

            if (doc == null)
                return NotFound();

            ViewBag.Categorias = new SelectList(_db.Categorias, "Id", "Nome");
            return View(doc);
        }

        // Editar documento (salvar)
        [HttpPost]
        public async Task<IActionResult> Editar(int id, Documento documento)
        {
            if (id != documento.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _db.Documentos.Update(documento);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Categorias = new SelectList(_db.Categorias, "Id", "Nome");
            return View(documento);
        }

        // Apagar documento (tela)
        public async Task<IActionResult> Apagar(int id)
        {
            var doc = await _db.Documentos
                .Include(d => d.Categoria)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null)
                return NotFound();

            return View(doc);
        }

        // Apagar documento (confirmar)
        [HttpPost, ActionName("Apagar")]
        public async Task<IActionResult> ConfirmarApagar(int id)
        {
            var doc = await _db.Documentos.FindAsync(id);

            if (doc != null)
            {
                _db.Documentos.Remove(doc);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
