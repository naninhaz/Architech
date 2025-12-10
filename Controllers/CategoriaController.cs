using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using architech.Data;
using architech.Models;

namespace architech.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly AppDbContext _db;

        public CategoriaController(AppDbContext context)
        {
            _db = context;
        }

        // Listar todas as categorias
        public async Task<IActionResult> Index()
        {
            var lista = await _db.Categorias.ToListAsync();
            return View(lista);
        }

        // Detalhes da categoria
        public async Task<IActionResult> Detalhes(int id)
        {
            var categoria = await _db.Categorias.FirstOrDefaultAsync(x => x.Id == id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        // Criar categoria (tela)
        public IActionResult Criar()
        {
            return View();
        }

        // Criar categoria (enviar dados)
        [HttpPost]
        public async Task<IActionResult> Criar(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _db.Categorias.Add(categoria);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(categoria);
        }

        // Editar categoria (tela)
        public async Task<IActionResult> Editar(int id)
        {
            var categoria = await _db.Categorias.FindAsync(id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        // Editar categoria (salvar)
        [HttpPost]
        public async Task<IActionResult> Editar(int id, Categoria categoria)
        {
            if (id != categoria.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _db.Categorias.Update(categoria);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(categoria);
        }

        // Apagar categoria (tela)
        public async Task<IActionResult> Apagar(int id)
        {
            var categoria = await _db.Categorias.FirstOrDefaultAsync(x => x.Id == id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        // Apagar categoria (confirmado)
        [HttpPost, ActionName("Apagar")]
        public async Task<IActionResult> ConfirmarApagar(int id)
        {
            var categoria = await _db.Categorias.FindAsync(id);

            if (categoria != null)
            {
                _db.Categorias.Remove(categoria);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}
