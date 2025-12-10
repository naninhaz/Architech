using Microsoft.AspNetCore.Mvc;
using architech.Models; // Importante estar minúsculo

namespace architech.Controllers
{
    public class MonitorController : Controller
    {
        public IActionResult Index()
        {
            var sensores = new List<MonitorViewModel>
            {
                new MonitorViewModel { NomeSala = "Sala Principal", Temperatura = 22.5, Status = "Ideal", CorStatus = "#00ff00", UltimaLeitura = DateTime.Now },
                new MonitorViewModel { NomeSala = "Servidor", Temperatura = 29.8, Status = "Alerta", CorStatus = "#ff6600", UltimaLeitura = DateTime.Now }
            };
            return View(sensores);
        }
    }
}