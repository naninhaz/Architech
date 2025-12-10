using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using architech.Data;
using architech.Models;

namespace architech.Controllers
{
    public class SensoresController : Controller
    {
        private readonly AppDbContext _db;

        public SensoresController(AppDbContext context)
        {
            _db = context;
        }

        // TELA DE MONITORAMENTO (Lista os sensores do banco)
        public async Task<IActionResult> Index()
        {
            return View(await _db.Sensores.ToListAsync());
        }

        // TELA DE CADASTRO (Simula o sensor enviando dados)
        public IActionResult Create()
        {
            return View();
        }

        // SALVAR NO BANCO (Recebe os dados e define a cor)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sensor sensor)
        {
            // Lógica Automática: Define Status e Cor baseado na temperatura
            if (sensor.Temperatura < 18) {
                sensor.Status = "Muito Frio";
                sensor.CorStatus = "#00ccff"; // Azul
            }
            else if (sensor.Temperatura > 26) {
                sensor.Status = "Alerta: Aquecimento";
                sensor.CorStatus = "#ff6600"; // Laranja/Vermelho
            }
            else {
                sensor.Status = "Ideal";
                sensor.CorStatus = "#00ff00"; // Verde
            }

            sensor.DataLeitura = DateTime.Now;

            if (ModelState.IsValid)
            {
                _db.Sensores.Add(sensor);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sensor);
        }

        // DELETAR (Para limpar o painel)
        public async Task<IActionResult> Deletar(int id)
        {
            var sensor = await _db.Sensores.FindAsync(id);
            if (sensor != null) {
                _db.Sensores.Remove(sensor);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}